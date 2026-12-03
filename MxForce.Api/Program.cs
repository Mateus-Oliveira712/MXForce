
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MXForce.API.Data;
using MXForce.API.Repositories;
using MXForce.API.Services;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ========================================
// CONTROLLERS
// ========================================
builder.Services.AddControllers();

// ========================================
// BANCO DE DADOS - SQL SERVER
// ========================================
builder.Services.AddDbContext<LojaDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString(
            "DefaultConnection")
    )
);

// ========================================
// REPOSITORIES
// ========================================
builder.Services.AddScoped<ProdutoRepository>();
builder.Services.AddScoped<ContaRepository>();
builder.Services.AddScoped<PedidoRepository>();

// ========================================
// SERVICES
// ========================================
builder.Services.AddScoped<ProdutoService>();
builder.Services.AddScoped<ContaService>();
builder.Services.AddScoped<PedidoService>();
builder.Services.AddScoped<TokenService>();

// ========================================
// AUTENTICAÇÃO JWT
// ========================================
var jwtKey = builder.Configuration["Jwt:Key"];

if (string.IsNullOrWhiteSpace(jwtKey) ||
    Encoding.UTF8.GetByteCount(jwtKey) < 32)
{
    throw new InvalidOperationException(
        "Configure Jwt:Key com pelo menos 32 bytes " +
        "nos User Secrets da API.");
}

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                ValidIssuer = builder.Configuration["Jwt:Issuer"],
                ValidAudience = builder.Configuration["Jwt:Audience"],

                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(jwtKey)
                ),

                ClockSkew = TimeSpan.Zero
            };
    });

builder.Services.AddAuthorization();

// ========================================
// SWAGGER
// ========================================
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ========================================
// CORS - MVC
// ========================================
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirMVC", policy =>
    {
        policy
            .WithOrigins("https://localhost:7255")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// ========================================
// CONSTRUIR A APLICAÇÃO
// ========================================
var app = builder.Build();

// ========================================
// SWAGGER EM DESENVOLVIMENTO
// ========================================
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ========================================
// MIDDLEWARES
// ========================================
app.UseHttpsRedirection();

app.UseCors("PermitirMVC");

// Primeiro identifica o usuário
app.UseAuthentication();

// Depois verifica as permissões
app.UseAuthorization();

// ========================================
// ROTAS
// ========================================
app.MapControllers();

// ========================================
// INICIAR API
// ========================================
app.Run();
