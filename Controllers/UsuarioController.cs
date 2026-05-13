using apiAutenticacaoo.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace apiAutenticacaoo.Controllers
{
    // Define que essa classe é um controller da API
    [ApiController]

    // Define a rota:
    // api/Usuario
    [Route("api/[controller]")]
    public class UsuarioController : ControllerBase
    {
        // Variável que recebe o service
        private readonly IUsuarioService _usuarioService;

        // Construtor com injeção de dependência
        public UsuarioController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        // Endpoint GET
        [HttpGet]

        // Método responsável por buscar usuários
        public async Task<IActionResult> BuscarUsuarios()
        {
            // Chama o service
            var usuarios = await _usuarioService.BuscarUsuarios();

            // Retorna status 200 OK com os dados
            return Ok(usuarios);
        }
    }
}