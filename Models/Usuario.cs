namespace apiAutenticacaoo.Models
{
    // Model que representa um usuário do sistema
    public class Usuario
    {
        // Id do usuário
        public int Id { get; set; }

        // Nome do usuário
        public string Nome { get; set; } = string.Empty;

        // Email do usuário
        public string Email { get; set; } = string.Empty;
    }
}