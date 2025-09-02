using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using FinancePlay.API.Models.Enums;

namespace FinancePlay.API.Models
{
    public class Extrato
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string CodigoExtrato { get; set; } = string.Empty;

        [Required]
        public int IdUsuario { get; set; }

        [ForeignKey(nameof(IdUsuario))]
        public Usuario? Usuario { get; set; }

        public DateTime DataUpload { get; set; } = DateTime.Now;

        [Required]
        public TipoArquivoExtrato TipoArquivo { get; set; }

        public string? NomeArquivoOriginal { get; set; }

        public string? HashArquivo { get; set; }

        public StatusProcessamentoExtrato Status { get; set; } = StatusProcessamentoExtrato.PROCESSANDO;

        public int TotalTransacoes { get; set; }

        public decimal ValorTotalGastos { get; set; }

        public decimal ValorTotalReceitas { get; set; }

        public DateTime? PeriodoInicio { get; set; }

        public DateTime? PeriodoFim { get; set; }

        public string? LogProcessamento { get; set; }
    }
}