using apiAutenticacaoo.Models;

namespace apiAutenticacaoo.Services.Interfaces
{
    // Interface responsável pelo contrato do service de usuário
    public interface IUsuarioService
    {
        // Método que retorna uma lista de usuários
        Task<List<Usuario>> BuscarUsuarios();
    }
}