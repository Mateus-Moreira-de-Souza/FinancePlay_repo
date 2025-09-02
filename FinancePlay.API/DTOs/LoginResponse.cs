namespace FinancePlay.API.DTOs
{
    public class LoginResponse
    {
        public string Token { get; set; } = string.Empty;
        public string Tipo { get; set; } = "Bearer";
        public int ExpiraEmMinutos { get; set; }
    }
}