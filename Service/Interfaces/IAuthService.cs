namespace apiAutenticacaoo.Services.Interfaces
{
    // Interface responsável pelas regras de autenticação
    public interface IAuthService
    {
        // Método de login
        Task<string> Login(string email, string senha);
    }
}