using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using FinancePlay.API.Models.Enums;

namespace FinancePlay.API.Models
{
    public class Transacao
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string CodigoTransacao { get; set; } = string.Empty;

        [Required]
        public int IdExtrato { get; set; }

        [ForeignKey(nameof(IdExtrato))]
        public Extrato? Extrato { get; set; }

        [Required]
        public DateTime DataTransacao { get; set; }

        [Required]
        public string DescricaoOriginal { get; set; } = string.Empty;

        public string? DescricaoLimpa { get; set; }

        [Required]
        public decimal Valor { get; set; }

        public string? Cnpj { get; set; }

        public string? Categoria { get; set; }

        public string? Subcategoria { get; set; }

        [Required]
        public TipoTransacao TipoTransacao { get; set; }

        public bool EhGastoEssencial { get; set; }

        public ConfiabilidadeCategoria ConfiabilidadeCategoria { get; set; } = ConfiabilidadeCategoria.MEDIA;

        public bool Processada { get; set; }
    }
}