using System.ComponentModel.DataAnnotations;

namespace FinancePlay.API.DTOs
{
    public class LoginRequest
    {
        [Required]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string SenhaPlano { get; set; } = string.Empty;
    }
}