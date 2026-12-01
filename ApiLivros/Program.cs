using ApiLivros.Contexts;
using ApiLivros.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

string conexao = builder.Configuration.GetConnectionString("Chapter") ?? "";
builder.Services.AddDbContext<ChapterContext>(opcoes =>
    opcoes.UseMySQL(conexao));                         // conexão com o MySQL
builder.Services.AddScoped<LivroRepository>();         // camada Repository
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();                                  // /openapi/v1.json
    app.UseSwaggerUI(opcoes =>                         // página /swagger
        opcoes.SwaggerEndpoint("/openapi/v1.json", "ApiLivros"));
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
