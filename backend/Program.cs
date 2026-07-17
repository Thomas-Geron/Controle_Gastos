using System.Text.Json.Serialization;
using Backend.Data;
using Microsoft.EntityFrameworkCore;

/*
 * Program.cs é o ponto de entrada da aplicação — equivalente ao main.py
 * de um projeto FastAPI. Aqui configuramos os SERVIÇOS (injeção de
 * dependência) e o PIPELINE de requisições (middlewares).
 */

var builder = WebApplication.CreateBuilder(args);

// ------------------- REGISTRO DE SERVIÇOS -------------------

// Controllers: habilita o padrão de rotas por classes (PessoasController etc.)
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Faz os enums serem serializados como texto ("Despesa"/"Receita")
        // em vez de números (0/1) — JSON mais legível para o front e
        // para quem avaliar a API.
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

// EF Core com SQLite: o banco é um arquivo local (controle_gastos.db),
// o que garante a PERSISTÊNCIA exigida pelo desafio sem precisar
// instalar um servidor de banco de dados.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=controle_gastos.db"));

// CORS: o front (Vite) roda em http://localhost:5173, uma "origem"
// diferente da API. Sem esta liberação, o navegador bloquearia as
// requisições do React (mesmo conceito do CORSMiddleware do FastAPI).
const string CorsPolicy = "Frontend";
builder.Services.AddCors(options =>
{
    options.AddPolicy(CorsPolicy, policy =>
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

// Swagger: documentação interativa da API (igual ao /docs do FastAPI).
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ------------------- INICIALIZAÇÃO DO BANCO -------------------

// EnsureCreated cria o arquivo .db e as tabelas na primeira execução.
// Para este desafio é a opção mais simples; em um projeto em produção,
// o ideal seriam Migrations (versionamento do schema).
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

// ------------------- PIPELINE DE REQUISIÇÕES -------------------

// Swagger habilitado sempre (facilita a avaliação do desafio).
// Acesse em: http://localhost:5000/swagger
app.UseSwagger();
app.UseSwaggerUI();

app.UseCors(CorsPolicy);

app.MapControllers(); // Conecta as rotas dos controllers ao pipeline

app.Run(); // Inicia o servidor (equivalente ao uvicorn)
