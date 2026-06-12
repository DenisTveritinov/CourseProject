namespace Hospital.PL.Models.Responses
{
    public class LoginResponse
    {
        public string Token { get; set; } = string.Empty;
        public string TokenType { get; set; } = "Bearer";
        public string Role { get; set; } = string.Empty;
        public string Explanation { get; set; } = string.Empty;
    }
}
