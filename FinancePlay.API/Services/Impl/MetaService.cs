using FinancePlay.API.Models;
using FinancePlay.API.Repositories;

namespace FinancePlay.API.Services.Impl
{
    public class MetaService : IMetaService
    {
        private readonly IMetaRepository _metaRepo;
        private readonly IUsuarioRepository _usuarioRepo;
        private readonly IConquistaRepository _conquistaRepo;
        private readonly IUsuarioConquistaRepository _usuarioConquistaRepo;

        public MetaService(IMetaRepository metaRepo, IUsuarioRepository usuarioRepo,
            IConquistaRepository conquistaRepo, IUsuarioConquistaRepository usuarioConquistaRepo)
        {
            _metaRepo = metaRepo;
            _usuarioRepo = usuarioRepo;
            _conquistaRepo = conquistaRepo;
            _usuarioConquistaRepo = usuarioConquistaRepo;
        }

        public async Task<Meta> CreateAsync(Meta model)
        {
            model.CodigoMeta = string.IsNullOrWhiteSpace(model.CodigoMeta) ? Guid.NewGuid().ToString("N").Substring(0,12) : model.CodigoMeta;
            await _metaRepo.AddAsync(model);
            await _metaRepo.SaveChangesAsync();
            return model;
        }

        public Task<Meta?> GetByCodigoAsync(string codigo) => _metaRepo.GetByCodigoAsync(codigo);

        public Task<IEnumerable<Meta>> GetByUsuarioAsync(int idUsuario) => _metaRepo.GetByUsuarioAsync(idUsuario);

        public async Task CalculateAsync(string codigo)
        {
            var meta = await _metaRepo.GetByCodigoAsync(codigo);
            if (meta is null) throw new Exception("Meta não encontrada");

            // use repository to calculate percentual and update status
            await _metaRepo.CalculateAndSetStatusAsync(meta);

            // Reload meta to get updated values
            meta = await _metaRepo.GetByCodigoAsync(codigo);
            if (meta is null) throw new Exception("Meta não encontrada após cálculo");

            if (meta.StatusMeta == "CONCLUIDA")
            {
                // Grant vidas to user
                var usuario = await _usuarioRepo.GetByIdAsync(meta.IdUsuario);
                if (usuario is not null)
                {
                    var vidasToAdd = meta.VidasGanhas + meta.BonusVidas;
                    usuario.Vidas += vidasToAdd;
                    _ = _usuarioRepo.Update(usuario);
                    await _usuarioRepo.SaveChangesAsync();

                    // Ensure conquista exists
                    var codigoConquista = "META_CONCLUIDA";
                    var conquista = await _conquistaRepo.GetByCodigoAsync(codigoConquista);
                    if (conquista is null)
                    {
                        conquista = new Conquista
                        {
                            Codigo = codigoConquista,
                            Nome = "Meta Concluída",
                            Descricao = "Conquista concedida ao concluir uma meta",
                            CategoriaConquista = "ECONOMIA",
                            VidasBonus = (int)meta.BonusVidas
                        };
                        await _conquistaRepo.AddAsync(conquista);
                        await _conquistaRepo.SaveChangesAsync();
                    }

                    // Create usuario conquista (avoid duplicates)
                    var existing = (await _usuarioConquistaRepo.FindAsync(uc => uc.IdUsuario == usuario.Id && uc.IdConquista == conquista.Id)).FirstOrDefault();
                    if (existing == null)
                    {
                        var uc = new UsuarioConquista
                        {
                            IdUsuario = usuario.Id,
                            IdConquista = conquista.Id,
                            MesReferencia = meta.Mes,
                            AnoReferencia = meta.Ano
                        };
                        await _usuarioConquistaRepo.AddAsync(uc);
                        await _usuarioConquistaRepo.SaveChangesAsync();
                    }
                }
            }
        }
    }
}