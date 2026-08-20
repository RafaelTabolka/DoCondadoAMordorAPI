using DoCondadoAMordor.Dominio.Entidades.GuardiaoEntidade;
using DoCondadoAMordor.Dominio.Interfaces.IRepositorio.CompanhiaRepositorio;
using DoCondadoAMordor.Dominio.Interfaces.IRepositorio.ExpedicaoRepositorio;
using DoCondadoAMordor.Dominio.Interfaces.IRepositorio.GuardiaoRepositorio;
using DoCondadoAMordor.Dominio.Interfaces.IServico;
using DoCondadoAMordor.Infra.CrossCutting.Extensoes.Seguranca;
using DoCondadoAMordor.Infra.Dados.Contexto;
using DoCondadoAMordor.Infra.Dados.Repositorio.CompanhiaRepositorio;
using DoCondadoAMordor.Infra.Dados.Repositorio.ExpedicaoRepositorio;
using DoCondadoAMordor.Infra.Dados.Repositorio.GuardiaoRepositorio;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Text;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Obtém as configurações utilizadas na autenticação JWT.
var chaveJwt =
    builder.Configuration["Jwt:Chave"]
    ?? throw new InvalidOperationException(
        "A chave JWT não foi configurada.");

var emissorJwt =
    builder.Configuration["Jwt:Emissor"]
    ?? throw new InvalidOperationException(
        "O emissor JWT não foi configurado.");

var audienciaJwt =
    builder.Configuration["Jwt:Audiencia"]
    ?? throw new InvalidOperationException(
        "A audiência JWT não foi configurada.");

// Obtém a configuração de conexão com o SQL Server.
var connectionString =
    builder.Configuration.GetConnectionString(
        "DoCondadoAMordorConnection")
    ?? throw new InvalidOperationException(
        "A connection string não foi configurada.");

// Adiciona suporte aos Controllers e configura o JSON.
builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        // Evita erros causados por referências circulares.
        options.JsonSerializerOptions.ReferenceHandler =
            ReferenceHandler.IgnoreCycles;

        // Organiza o JSON para facilitar sua leitura.
        options.JsonSerializerOptions.WriteIndented = true;

        // Retorna os enums como texto.
        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter());
    });

// Configura a autenticação utilizando JWT.
builder.Services
    .AddAuthentication(
        JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                // Verifica quem criou o token.
                ValidateIssuer = true,

                // Verifica para qual aplicação o token foi criado.
                ValidateAudience = true,

                // Verifica se o token ainda está válido.
                ValidateLifetime = true,

                // Verifica a assinatura do token.
                ValidateIssuerSigningKey = true,

                // Define o emissor esperado.
                ValidIssuer = emissorJwt,

                // Define a audiência esperada.
                ValidAudience = audienciaJwt,

                // Define a chave utilizada para validar o token.
                IssuerSigningKey =
                    new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(chaveJwt)),

                // Define a claim "papel" como papel do usuário.
                RoleClaimType = "papel"
            };
    });

// Adiciona suporte às regras de autorização.
builder.Services.AddAuthorization();

// Registra o contexto responsável pelo acesso ao banco.
builder.Services.AddDbContext<DoCondadoAMordorContexto>(
    options =>
    {
        // Configura o uso do SQL Server.
        options.UseSqlServer(connectionString);

        // Exibe os valores das consultas somente em desenvolvimento.
        if (builder.Environment.IsDevelopment())
            options.EnableSensitiveDataLogging();
    });

// Registra os repositórios utilizados pelos Handlers.
builder.Services.AddScoped<
    IRepositorioCompanhia,
    RepositorioCompanhia>();

builder.Services.AddScoped<
    IRepositorioExpedicao,
    RepositorioExpedicao>();

builder.Services.AddScoped<
    IRepositorioGuardiao,
    RepositorioGuardiao>();

// Registra o serviço responsável pelo hash das senhas.
builder.Services.AddScoped<
    IPasswordHasher<Guardiao>,
    PasswordHasher<Guardiao>>();

// Registra o serviço responsável por gerar tokens JWT.
builder.Services.AddScoped<
    IServicoToken,
    ServicoToken>();

// Localiza e registra os Requests e Handlers do MediatR.
var assemblies = AppDomain.CurrentDomain.GetAssemblies();

builder.Services.AddMediatR(configuration =>
    configuration.RegisterServicesFromAssemblies(
        assemblies));

// Permite que o Swagger encontre os endpoints da API.
builder.Services.AddEndpointsApiExplorer();

// Configura a documentação e os testes pelo Swagger.
builder.Services.AddSwaggerGen(options =>
{
    // Informa ao Swagger que a API utiliza JWT Bearer.
    options.AddSecurityDefinition(
        "Bearer",
        new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Description = "Informe somente o token JWT.",
            In = ParameterLocation.Header,
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT"
        });

    // Faz o Swagger enviar o token nas rotas protegidas.
    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [
                new OpenApiSecuritySchemeReference(
                    "Bearer",
                    document)
            ] = []
        });
});

// Constrói a aplicação com as configurações anteriores.
var app = builder.Build();

// Gera o documento utilizado pelo Swagger.
app.UseSwagger();

// Disponibiliza a interface visual do Swagger.
app.UseSwaggerUI();

// Redireciona requisições HTTP para HTTPS.
app.UseHttpsRedirection();

// Lê e valida o token enviado na requisição.
app.UseAuthentication();

// Verifica se o usuário pode acessar a rota.
app.UseAuthorization();

// Mapeia as rotas definidas nos Controllers.
app.MapControllers();

// Inicia a aplicação.
app.Run();
