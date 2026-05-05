using System.Text;
using CisApi.Data;
using CisApi.Services;
using DotNetEnv;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

var currentDirectory = Directory.GetCurrentDirectory();
var envFilePath = Path.Combine(currentDirectory, ".env");

Env.Load(envFilePath);
builder.Configuration.AddEnvironmentVariables();


var connectionString = Environment.GetEnvironmentVariable("DefaultConnection") 
                      ?? builder.Configuration.GetConnectionString("DefaultConnection");

Console.WriteLine("------------------------------------------");
Console.WriteLine($"Diretório atual: {currentDirectory}");
Console.WriteLine($"O arquivo .env existe aqui? {File.Exists(envFilePath)}");

if (string.IsNullOrEmpty(connectionString)) 
{
    Console.WriteLine("ERRO: Variável 'DefaultConnection' não encontrada!");
}
else 
{
    Console.WriteLine("SUCESSO: String de conexão carregada com sucesso.");
}
Console.WriteLine("------------------------------------------");


builder.Services.AddSingleton<MongoDbContext>();


builder.Services.AddHttpClient("UserApi", client =>
{
    client.BaseAddress = new Uri(Environment.GetEnvironmentVariable("USER_API_URL") ?? "http://localhost:8080");
});


var jwtSecret = Environment.GetEnvironmentVariable("Jwt__SecretKey") 
                ?? builder.Configuration["Jwt:SecretKey"]
                ?? "chave-secreta-de-backup-caso-env-falhe-12345";

var secretKey = Encoding.UTF8.GetBytes(jwtSecret);

JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(secretKey),
            ValidateIssuer = true,
            ValidIssuer = Environment.GetEnvironmentVariable("Jwt__Issuer") ?? "user-api",
            ValidateAudience = false,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero 
        };
    });


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "CIS API", Version = "v1" });
    
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Insira o token JWT desta forma: Bearer {seu_token}"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            new string[] {}
        }
    } );
});


builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.AddScoped<ITopicService, TopicService>();
builder.Services.AddScoped<IVoteService, VoteService>();
builder.Services.AddScoped<IIdeaService, IdeaService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c => 
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "CIS API v1");
    c.RoutePrefix = "swagger"; 
});

app.UseAuthentication(); 
app.UseAuthorization();
app.MapControllers();

app.Run();

public partial class Program { }