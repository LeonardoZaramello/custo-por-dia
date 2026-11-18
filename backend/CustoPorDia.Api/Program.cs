using System.IdentityModel.Tokens.Jwt;
using System.Text;
using CustoPorDia.Api.Auth;
using CustoPorDia.Api.Data;
using CustoPorDia.Api.Endpoints;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using MySqlConnector;

JwtSecurityTokenHandler.DefaultMapInboundClaims = false;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// No Windows, o provider padrão de EventLog pode falhar ao gravar na fonte
// ".NET Runtime" sem privilégios administrativos. Console e Debug bastam para o app.
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

string? connectionString = builder.Configuration.GetConnectionString("MySql");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "A connection string 'MySql' não foi configurada. Use appsettings.Development.json ou a variável ConnectionStrings__MySql.");
}

JwtOptions jwtOptions = builder.Configuration
    .GetSection(JwtOptions.SectionName)
    .Get<JwtOptions>()
    ?? throw new InvalidOperationException("A seção 'Jwt' não foi configurada.");

if (string.IsNullOrWhiteSpace(jwtOptions.Issuer) ||
    string.IsNullOrWhiteSpace(jwtOptions.Audience))
{
    throw new InvalidOperationException("Jwt:Issuer e Jwt:Audience são obrigatórios.");
}

if (string.IsNullOrWhiteSpace(jwtOptions.Key) ||
    Encoding.UTF8.GetByteCount(jwtOptions.Key) < 32)
{
    throw new InvalidOperationException(
        "Jwt:Key é obrigatória e deve ter pelo menos 32 bytes. Configure por variável de ambiente em produção.");
}

if (jwtOptions.ExpirationMinutes is < 5 or > 1440)
{
    throw new InvalidOperationException("Jwt:ExpirationMinutes deve ficar entre 5 e 1440.");
}

builder.Services.Configure<JwtOptions>(
    builder.Configuration.GetSection(JwtOptions.SectionName));

builder.Services.AddMySqlDataSource(connectionString);
builder.Services.AddSingleton<ISimulationRepository, SimulationRepository>();
builder.Services.AddSingleton<IUserRepository, UserRepository>();
builder.Services.AddSingleton<IPasswordHasher<UserRecord>, PasswordHasher<UserRecord>>();
builder.Services.AddSingleton<JwtTokenService>();
builder.Services.AddHostedService<DatabaseInitializer>();
builder.Services.AddProblemDetails();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtOptions.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Key)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30),
            NameClaimType = "name",
            RoleClaimType = "role"
        };
    });

builder.Services.AddAuthorization();

string[] allowedOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>() ?? [];

if (allowedOrigins.Length > 0)
{
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("frontend", policy =>
            policy.WithOrigins(allowedOrigins)
                .AllowAnyHeader()
                .AllowAnyMethod());
    });
}

WebApplication app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler();
}

if (allowedOrigins.Length > 0)
{
    app.UseCors("frontend");
}

app.UseAuthentication();
app.UseAuthorization();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapAuthEndpoints();
app.MapCalculationEndpoints();
app.MapSimulationEndpoints();
app.MapHealthEndpoints();

string webRoot = app.Environment.WebRootPath ?? string.Empty;
string spaIndex = Path.Combine(webRoot, "index.html");

if (File.Exists(spaIndex))
{
    app.MapFallbackToFile("index.html");
}
else
{
    app.MapGet("/", () => Results.Ok(new
    {
        name = "Custo por Dia API",
        status = "online",
        endpoints = new[]
        {
            "POST /api/v1/auth/register",
            "POST /api/v1/auth/login",
            "GET  /api/v1/auth/me",
            "POST /api/v1/calculations",
            "GET  /api/v1/simulations",
            "POST /api/v1/simulations",
            "GET  /health"
        }
    }));
}

app.Run();

public partial class Program
{
}
