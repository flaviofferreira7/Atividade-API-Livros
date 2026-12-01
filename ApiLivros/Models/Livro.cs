// Define o namespace (organização lógica) onde a classe de modelo está localizada
namespace ApiLivros.Models;

// Declara a classe pública 'Livro', que representa a tabela 'Livros' do banco de dados
public class Livro
{
    // Propriedade que representa a chave primária (identificador único) do livro
    public int Id { get; set; }

    // Propriedade para o título do livro, inicializada como string vazia para evitar valores nulos
    public string Titulo { get; set; } = "";

    // Propriedade para a quantidade de páginas; o '?' indica que pode aceitar valores nulos (null)
    public int? QuantidadePaginas { get; set; } // ? = pode ser nulo no banco

    // Propriedade booleana (verdadeiro/falso) que indica disponibilidade; também aceita nulo (?)
    public bool? Disponivel { get; set; }
}
