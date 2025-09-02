Registro de usuários (API) — ✅ Implementado (POST /api/auth/register)

Login / geração de JWT — ✅ Implementado (POST /api/auth/login)

CRUD básico de usuários (list/get) — ✅ Implementado (GET /api/usuarios, GET /api/usuarios/{id})

Upload/registro de extrato — ✅ Básico implementado (POST /api/extratos) (upload de arquivo físico não processado automaticamente)

Cadastro e listagem de transações — ✅ Implementado (GET /api/transacoes/extrato/{idExtrato}, POST /api/transacoes)

Mapeamento das models para o banco (Usuario, Extrato, Transacao) — ✅ Implementado

Conexão com MySQL via EF Core (Pomelo) — ✅ Implementado (DbContext configurado)

Swagger com autenticação JWT — ✅ Implementado

Repository Pattern (genérico + específicos) — ✅ Implementado

Unit of Work / SaveChanges encapsulado — ❌ Parcial (repositório tem SaveChangesAsync; UnitOfWork não implementado neste pacote)

Sistema de Metas (criar/listar) — ✅ Implementado (Meta model, service, controller)

Cálculo de metas (percentual) — ✅ Implementado (método CalculateAndSetStatusAsync)

Concessão de vidas por meta concluída — ✅ Implementado (MetaService agora concede vidas)

Registro de conquistas do usuário — ✅ Implementado (UsuarioConquista e criação automática para META_CONCLUIDA)

Sistema de categorias / CNAE / Empresas (cache Receita) — ❌ Pendente (model/logic não implementados)

Ranking mensal / histórico — ❌ Pendente

Gamificação: vidas, níveis e bônus — ✅ Parcial (vidas implementadas; níveis e evolução automática pendentes)

Configurações do usuário (tema, notificações) — ❌ Pendente

Logs do sistema (auditoria) — ❌ Pendente

Importação/Parse avançado de extratos (OFX, PDF) — ❌ Pendente