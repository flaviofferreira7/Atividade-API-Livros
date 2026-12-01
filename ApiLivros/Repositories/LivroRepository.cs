// Importa o namespace onde está o contexto do banco de dados ('ChapterContext')
using ApiLivros.Contexts;

// Importa o namespace onde está a classe de modelo ('Livro')
using ApiLivros.Models;

// Define o namespace (organização lógica) onde a classe de repositório está localizada
namespace ApiLivros.Repositories;

// Repository: o único lugar que conversa com o banco
// Centraliza e isola as operações de acesso a dados (consultas, inserções, etc.) do restante da aplicação
public class LivroRepository
{
    // Campo privado e somente leitura ('readonly') que guarda a instância do contexto do banco de dados
    private readonly ChapterContext _context;

    // Construtor da classe que recebe o 'ChapterContext' por meio de Injeção de Dependência
    public LivroRepository(ChapterContext context)
    {
        // Atribui o contexto recebido ao campo privado da classe para que os métodos possam usá-lo
        _context = context;
    }

    // Método público que retorna uma lista com todos os livros cadastrados no banco
    public List<Livro> Listar()
    {
        // Acessa a tabela 'Livros' através do contexto e converte os registros em uma lista (executa um SELECT * FROM Livros)
        return _context.Livros.ToList(); // SELECT
    }

    // Método público que busca um livro específico pelo seu 'Id'
    // O '?' em 'Livro?' indica que o retorno pode ser nulo caso nenhum livro seja encontrado com esse Id
    public Livro? BuscarPorId(int id)
    {
        // Procura na tabela 'Livros' o registro correspondente à chave primária informada (executa um SELECT ... WHERE Id = id)
        return _context.Livros.Find(id); // SELECT ... WHERE Id
    }


    // Método público para cadastrar um novo livro no banco de dados (não retorna valor: 'void')
    public void Cadastrar(Livro livro)
        {
        // Verifica se o título do livro está nulo, vazio ou contém apenas espaços em branco
        if (string.IsNullOrWhiteSpace(livro.Titulo))
        // Caso esteja inválido, interrompe a execução e lança uma exceção de argumento inválido
        throw new ArgumentException("O título é obrigatório."); // lança

        // Garante que o Id seja 0 antes de inserir, evitando conflitos com o auto-incremento
        livro.Id = 0;                       // quem gera o Id é o banco
    
        // Prepara o objeto 'livro' para ser inserido na tabela 'Livros' do contexto
        _context.Livros.Add(livro);         // INSERT
    
        // Efetiva e salva todas as alterações pendentes no banco de dados
        _context.SaveChanges();
    }

    // Método público para atualizar um livro existente pelo seu 'id'; retorna 'true' se conseguir ou 'false' se não encontrar
    public bool Atualizar(int id, Livro livro)
    {
        // Busca o registro atual do livro no banco de dados usando o 'id' informado
        Livro? livroBanco = _context.Livros.Find(id);
    
        // Se nenhum livro for encontrado com esse Id, retorna 'false' para indicar falha na operação
        if (livroBanco == null) return false;

        // Atualiza as propriedades do objeto rastreado pelo banco com os novos dados recebidos
        livroBanco.Titulo = livro.Titulo;
        livroBanco.QuantidadePaginas = livro.QuantidadePaginas;
        livroBanco.Disponivel = livro.Disponivel;
    
        // Persiste as modificações no banco de dados (gera o comando UPDATE no SQL)
        _context.SaveChanges();             // UPDATE

        // Retorna 'true' confirmando que o registro foi atualizado com sucesso
        return true;
    }

    // Método público para remover um livro pelo 'id'; retorna 'true' se conseguir ou 'false' se não encontrar
    public bool Deletar(int id)
    {
        // Procura o livro no banco de dados correspondente ao 'id' informado
        Livro? livro = _context.Livros.Find(id);
    
        // Se nenhum registro for encontrado, retorna 'false' para indicar que não há o que deletar
        if (livro == null) return false;

        // Marca o objeto 'livro' para ser removido da tabela 'Livros' no contexto
        _context.Livros.Remove(livro); // DELETE
    
        // Efetiva a exclusão no banco de dados (executa o comando DELETE no SQL)
        _context.SaveChanges();
    
        // Retorna 'true' confirmando que o registro foi excluído com sucesso
        return true;
    }
}