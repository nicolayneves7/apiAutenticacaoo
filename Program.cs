using apiAutenticacaoo.Services;
using apiAutenticacaoo.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Adiciona suporte para controllers
builder.Services.AddControllers();

// Habilita exploração de endpoints
builder.Services.AddEndpointsApiExplorer();

// Habilita Swagger
builder.Services.AddSwaggerGen();


// ==========================
// INJEÇÃO DE DEPENDÊNCIA
// ==========================

// Sempre que alguém pedir IUsuarioService,
// o ASP.NET entrega UsuarioService
builder.Services.AddScoped<IUsuarioService, UsuarioService>();

// Sempre que alguém pedir IAuthService,
// o ASP.NET entrega AuthService
builder.Services.AddScoped<IAuthService, AuthService>();


var app = builder.Build();

// Se estiver em desenvolvimento
if (app.Environment.IsDevelopment())
{
    // Habilita Swagger JSON
    app.UseSwagger();

    // Habilita interface visual do Swagger
    app.UseSwaggerUI();
}

// Redireciona para HTTPS
app.UseHttpsRedirection();

// Middleware de autorização
app.UseAuthorization();

// Mapeia os controllers
app.MapControllers();

// Inicia a aplicação
app.Run();