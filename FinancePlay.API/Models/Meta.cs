using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinancePlay.API.Models
{
    public class Meta
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string CodigoMeta { get; set; } = string.Empty;

        [Required]
        public int IdUsuario { get; set; }

        [Required]
        public string Titulo { get; set; } = string.Empty;

        public string? Descricao { get; set; }

        [Required]
        public string TipoMeta { get; set; } = "MENSAL"; // MENSAL, CATEGORIA, CUSTOM

        public string? CategoriaAlvo { get; set; }

        [Column(TypeName = "decimal(12,2)")]
        public decimal ValorMeta { get; set; }

        [Column(TypeName = "decimal(12,2)")]
        public decimal ValorGastoReal { get; set; } = 0;

        [Column(TypeName = "decimal(7,4)")]
        public decimal PercentualEconomia { get; set; } = 0;

        public string StatusMeta { get; set; } = "ATIVA"; // ATIVA, CONCLUIDA, FALHOU, CANCELADA

        public int VidasGanhas { get; set; } = 0;

        public int BonusVidas { get; set; } = 0;

        public int Mes { get; set; }

        public int Ano { get; set; }

        public DateTime DataCriacao { get; set; } = DateTime.Now;

        public DateTime? DataCalculo { get; set; }
    }
}