using System;
using System.ComponentModel.DataAnnotations;
using FinancePlay.API.Models.Enums;

namespace FinancePlay.API.Models
{
    public class Usuario
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(12)]
        public string CodigoUsuario { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string Nome { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string CpfHash { get; set; } = string.Empty;

        [Required]
        public DateTime DataNascimento { get; set; }

        [Required]
        public string SenhaHash { get; set; } = string.Empty;

        public int Vidas { get; set; } = 50;

        public NivelUsuario NivelUsuario { get; set; } = NivelUsuario.INICIANTE;

        public StatusConta StatusConta { get; set; } = StatusConta.ATIVA;

        public DateTime? UltimoAcesso { get; set; }

        public int TentativasLogin { get; set; }

        public DateTime? BloqueadoAte { get; set; }

        public decimal RendaMensal { get; set; } = 0;

        public decimal MetaPreservacaoPercentual { get; set; } = 0.20m;

        public DateTime DataCadastro { get; set; } = DateTime.Now;

        public DateTime DataAtualizacao { get; set; } = DateTime.Now;
    }
}