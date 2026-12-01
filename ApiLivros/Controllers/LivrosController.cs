// Importa o namespace onde está a classe de modelo ('Livro')
using ApiLivros.Models;

// Importa o namespace onde está o repositório ('LivroRepository') para acessar os dados
using ApiLivros.Repositories;

// Importa o namespace do ASP.NET Core MVC, necessário para criar Controllers e rotas HTTP
using Microsoft.AspNetCore.Mvc;

// Define o namespace (organização lógica) onde a classe do controlador está localizada
namespace ApiLivros.Controllers;

// Indica que esta classe é um controlador de API, ativando comportamentos padrão (como validação automática de modelos)
[ApiController]

// Define a rota base para acessar os endpoints deste controlador (ex: "api/livros", substituindo '[controller]' pelo nome da classe)
[Route("api/[controller]")]

// Declara a classe 'LivrosController' herdando de 'ControllerBase' (classe base para APIs no ASP.NET Core sem suporte a Views)
public class LivrosController : ControllerBase
{
    // Campo privado e somente leitura ('readonly') para armazenar a instância do repositório
    private readonly LivroRepository _repository;

    // Construtor que recebe o 'LivroRepository' por Injeção de Dependência
    public LivrosController(LivroRepository repository)
    {
        // Atribui o repositório recebido ao campo privado da classe para uso nos endpoints
        _repository = repository; // recebe o Repository pronto
    }

    // Define que este método responde a requisições HTTP do tipo GET na rota base ("api/livros")
    [HttpGet] // GET /api/livros
    public IActionResult Listar()
    {
        // Chama o método Listar() do repositório e retorna o status HTTP 200 (OK) com a lista de livros no corpo da resposta
        return Ok(_repository.Listar()); // 200
    }

    // Define um endpoint GET que recebe um parâmetro 'id' diretamente na URL (ex: "api/livros/1")
    [HttpGet("{id}")] // GET /api/livros/1
    public IActionResult BuscarPorId(int id)
    {
        // Busca o livro correspondente ao 'id' no repositório (pode retornar nulo)
        Livro? livro = _repository.BuscarPorId(id);

        // Se o livro não existir, retorna o status HTTP 404 (Not Found) com uma mensagem informativa
        if (livro == null) return NotFound("Livro não encontrado."); // 404

        // Caso o livro seja encontrado, retorna o status HTTP 200 (OK) com os dados do livro
        return Ok(livro); // 200
    }

    // Define que este método responde a requisições HTTP do tipo POST na rota base ("api/livros")
    [HttpPost] // POST /api/livros
    public IActionResult Cadastrar(Livro livro)
    {
        // Inicia um bloco 'try' para tentar executar o cadastro e capturar possíveis falhas
        try // tenta
        {
        // Chama o método do repositório para validar e salvar o novo livro no banco de dados
        _repository.Cadastrar(livro);

        // Retorna o status HTTP 201 (Created), informando a rota para consultar o novo recurso ('BuscarPorId'),
        // o 'Id' gerado pelo banco e os dados do livro cadastrado no corpo da resposta
        return CreatedAtAction(nameof(BuscarPorId), new { id = livro.Id }, livro); // 201
        }
        // Captura erros específicos de validação (como título vazio, lançados pelo repositório)
        catch (ArgumentException erro) // captura o erro do cliente
        {
        // Retorna o status HTTP 400 (Bad Request) junto com a mensagem explicando o que foi enviado incorretamente
        return BadRequest(erro.Message); // 400
        }
        // Captura qualquer outra exceção inesperada (como falha de conexão com o banco de dados)
        catch (Exception) // captura qualquer outro erro
        {
        // Retorna o status HTTP 500 (Internal Server Error) com uma mensagem genérica para não expor detalhes internos
        return StatusCode(500, "Erro ao cadastrar o livro."); // 500
        }
    }

    // Define que este método responde a requisições HTTP do tipo PUT, recebendo o 'id' pela URL (ex: "api/livros/1")
    [HttpPut("{id}")] // PUT /api/livros/1
    public IActionResult Atualizar(int id, Livro livro)
    {
        // Tenta atualizar o livro no repositório passando o 'id' e os novos dados;
        // Se o método retornar 'false' (!), significa que o livro não existe e retorna o status HTTP 404 (Not Found)
        if (!_repository.Atualizar(id, livro)) return NotFound("Livro não encontrado.");

        // Caso a atualização seja bem-sucedida, retorna o status HTTP 204 (No Content),
        // indicando que a operação deu certo, mas não há conteúdo para devolver no corpo da resposta
        return NoContent(); // 204
    }

    // Define que este método responde a requisições HTTP do tipo DELETE recebendo o 'id' na URL (ex: "api/livros/1")
    [HttpDelete("{id}")] // DELETE /api/livros/1
    public IActionResult Excluir(int id)
    {
        // Chama o método Deletar() do repositório; se retornar 'false' (!), devolve o status HTTP 404 (Not Found)
        if (!_repository.Deletar(id)) return NotFound("Livro não encontrado."); // 404

        // Caso a exclusão seja bem-sucedida, retorna o status HTTP 204 (No Content),
        // indicando que a operação funcionou e não há corpo de resposta a retornar
        return NoContent(); // 204
    }

}
