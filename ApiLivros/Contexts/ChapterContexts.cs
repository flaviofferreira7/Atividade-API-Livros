// Importa o namespace onde está a classe de modelo 'Livro'
using ApiLivros.Models;

// Importa a biblioteca do Entity Framework Core, responsável pelo mapeamento entre objetos e banco de dados (ORM)
using Microsoft.EntityFrameworkCore;

// Define o namespace (organização lógica) onde a classe de contexto está localizada
namespace ApiLivros.Contexts;

// Context: a "ponte" entre o C# e o banco de dados
// A classe 'ChapterContext' herda de 'DbContext' (classe base do Entity Framework para gerenciar a sessão com o banco)
public class ChapterContext : DbContext
{
    // Construtor da classe que recebe as opções de configuração (como a string de conexão definida no Program.cs)
    // O ': base(options)' repassa essas configurações para a classe pai (DbContext)
    public ChapterContext(DbContextOptions<ChapterContext> options)
        : base(options) { }

    // Representa a tabela 'Livros' no banco de dados, permitindo realizar consultas e alterações através da classe 'Livro'
    public DbSet<Livro> Livros { get; set; } // tabela Livros
}
