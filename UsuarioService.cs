using apiAutenticacaoo.Models;
using apiAutenticacaoo.Services.Interfaces;

namespace apiAutenticacaoo.Services
{
    // Service responsável pelas regras de negócio do usuário
    public class UsuarioService : IUsuarioService
    {
        // Método que busca usuários
        public async Task<List<Usuario>> BuscarUsuarios()
        {
            // Lista fake criada apenas para exemplo
            var usuarios = new List<Usuario>
            {
                new Usuario
                {
                    Id = 1,
                    Nome = "Nicolay",
                    Email = "teste@email.com"
                }
            };

            // Retorna a lista de usuários
            return await Task.FromResult(usuarios);
        }
    }
}