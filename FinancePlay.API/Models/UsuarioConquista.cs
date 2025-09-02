using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinancePlay.API.Models
{
    public class UsuarioConquista
    {
        [Key]
        public int Id { get; set; }
        public int IdUsuario { get; set; }
        [ForeignKey(nameof(IdUsuario))]
        public Usuario? Usuario { get; set; }
        public int IdConquista { get; set; }
        [ForeignKey(nameof(IdConquista))]
        public Conquista? Conquista { get; set; }
        public DateTime DataConquista { get; set; } = DateTime.Now;
        public int? MesReferencia { get; set; }
        public int? AnoReferencia { get; set; }
    }
}