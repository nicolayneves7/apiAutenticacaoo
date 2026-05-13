using apiAutenticacaoo.Services.Interfaces;

namespace apiAutenticacaoo.Services
{
    // Service responsável pela autenticação
    public class AuthService : IAuthService
    {
        // Método de login
        public async Task<string> Login(string email, string senha)
        {
            // Verifica se o email e senha estão corretos
            if (email == "admin@email.com" && senha == "123")
            {
                // Retorna mensagem de sucesso
                return await Task.FromResult("Login realizado");
            }

            // Retorna mensagem de erro
            return await Task.FromResult("Usuário inválido");
        }
    }
}