using System;
using System.ComponentModel.DataAnnotations;

namespace FinancePlay.API.Models
{
    public class Conquista
    {
        [Key]
        public int Id { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nome { get; set; } = string.Empty;
        public string? Descricao { get; set; }
        public string CategoriaConquista { get; set; } = "ESPECIAL";
        public int VidasBonus { get; set; } = 0;
        public string? CondicaoJson { get; set; }
        public bool Ativa { get; set; } = true;
    }
}