
using Repository.Data;
using Repository.Repositories;
using Service;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddScoped<DbConnectionFactory>();

// Reposit�rios
builder.Services.AddScoped<UsuarioRepository>();

// Servi�os de dom�nio
builder.Services.AddScoped<UsuarioService>();

builder.Services.AddControllers();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// Rota simples para testar se a API est� respondendo (acesse http://localhost:5089 ou http://localhost:5089/ping)
app.MapGet("/ping", () => Results.Ok(new { mensagem = "API ok", data = DateTime.Now }));

app.Run();
