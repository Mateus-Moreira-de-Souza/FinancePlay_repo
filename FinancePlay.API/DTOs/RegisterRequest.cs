using System;
using System.ComponentModel.DataAnnotations;

namespace FinancePlay.API.DTOs
{
    public class RegisterRequest
    {
        [Required]
        public string Nome { get; set; } = string.Empty;

        [Required]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string CodigoUsuario { get; set; } = string.Empty;

        [Required]
        public DateTime DataNascimento { get; set; }

        [Required]
        public string CpfPlano { get; set; } = string.Empty;

        [Required]
        public string SenhaPlano { get; set; } = string.Empty;
    }
}