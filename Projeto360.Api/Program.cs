
using DataAcces.Repositorio;
using Microsoft.EntityFrameworkCore;
using Projeto360.Aplicacao;
using Projeto360.Servicos.Interfaces;
using Projeto360.Servicos;
using Projeto360.Repositorio;


var builder = WebApplication.CreateBuilder(args);

// Aplicação
builder.Services.AddScoped<IUsuarioAplicacao, UsuarioAplicacao>();


// Repositórios
builder.Services.AddScoped<IUsuarioRepositorio, UsuarioRepositorio>();

// Serviços externos
builder.Services.AddScoped<IJsonPlaceHolderServico, JsonPlaceHolderServico>();



builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(builder =>
    {
        builder.WithOrigins("http://localhost:3000") 
               .SetIsOriginAllowedToAllowWildcardSubdomains()
               .AllowAnyHeader()
               .AllowAnyMethod();
    });
});

builder.Services.AddControllers();


// Adicionar o serviço de banco de dados
builder.Services.AddDbContext<Projeto360Contexto>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Saiba mais sobre como configurar Swagger/OpenAPI em https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configurar o pipeline de solicitação HTTP.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseCors();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
