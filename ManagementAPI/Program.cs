using Microsoft.OpenApi.Models;
using ManagementApplication.Services;
using ManagementInfrastructure.Context;
using ManagementInfrastructure.Repositories;
using MicroserviceCore.Configuration;
using MicroserviceCore.Middleware;
using MessageBus.Configuration;
using ManagementApplication.Services.Organization;
using ManagementApplication.Services.Profile;
using ManagementApplication.Services.GestaoUsuario;
using ManagementApplication.Services.Identity;
using ManagementApplication.Services.Convite;
using ManagementApplication.Services.Integrations;

var builder = WebApplication.CreateBuilder(args);
bool isDevelopment = builder.Environment.IsDevelopment();
builder.AddJsonFile();

if (isDevelopment)
{
    builder.Configuration.AddUserSecrets<Program>();
}
// Add o contexto de banco de dados
builder.Services.AddContextCustomConfiguration<ManagementContext>(builder.Configuration);

// Add os controllers
builder.Services.AddExtensionConfiguration();

// Add configurações do cors
builder.Services.AddCustomCors();

// Add configurações do swagger
var infoApi = new OpenApiInfo
{
    Version = "v1",
    Title = "Management API",
    Description = "Controla as operações de criação de usuário do sistema",
    Contact = new()
    {
        Name = "",
        Email = "",
        Url = new Uri(uriString: "https://www.linkedin.com/in/fernandes-marcelo/")
    },
    License = new()
    {
        Name = "MIT",
        Url = new Uri(uriString: "https://opensorce.org/licenses/MIT")
    }
};
builder.Services.AddSwaggerConfiguration(infoApi);

// ========== Autenticação JWT com JWKS (API Consumer) ==========
builder.Services.AddJwtAuthenticationConsumer(builder.Configuration);

// Commands

// Handler
builder.Services.AddMediatR(c => c.RegisterServicesFromAssemblyContaining<Program>());
builder.Services.AddMessageBusRequest(builder.Configuration);

// Add Unit of Work e Repositórios
builder.Services.AddScoped<IManagementUnitOfWork, ManagementUnitOfWork>();

// Add Services Especializados
builder.Services.AddScoped<ISendEmail, SendEmail>();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddScoped<IAtivacaoContaService, AtivacaoContaService>();
builder.Services.AddScoped<IConviteService, ConviteService>();
builder.Services.AddScoped<IPerfilService, PerfilService>();
builder.Services.AddScoped<IGestaoUsuarioService, GestaoUsuarioService>();
builder.Services.AddScoped<IGestaoWorkspaceService, GestaoWorkspaceService>();
builder.Services.AddScoped<IHierarquiaWorkspaceService, HierarquiaWorkspaceService>();

// Add Facade (Interface única para API)
builder.Services.AddScoped<IManagementFacade, ManagementFacade>();

var app = builder.Build();

app.UseSwaggerConfiguration(isDevelopment);

app.UseCustomCors();

app.UseHttpsRedirection();

// Autenticação com refresh automático de token via cookie
app.UseAuthenticationWithTokenRefresh();

app.MapControllers();

//app.UseCustomError();

app.Run();

// Torna a classe Program acessível para testes de integração
public partial class Program { }