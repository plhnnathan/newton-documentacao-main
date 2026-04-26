[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[Tags("Livros")]
public class LivrosController : ControllerBase
{
    private readonly BibliotecaRepository _repo;

    public LivrosController(BibliotecaRepository repo) => _repo = repo;

    /// <summary>
    /// Lista todos os livros com paginação.
    /// </summary>
    /// <param name="pagina">Número da página.</param>
    /// <param name="tamanhoPagina">Quantidade de itens por página.</param>
    /// <response code="200">Lista paginada de livros.</response>
    [HttpGet]
    [ProducesResponseType(typeof(RespostaPaginada<Livro>), StatusCodes.Status200OK)]
    public IActionResult ObterTodos([FromQuery] int pagina = 1, [FromQuery] int tamanhoPagina = 10)
    {
        var resultado = _repo.ObterLivros(pagina, tamanhoPagina);
        return Ok(resultado);
    }

    /// <summary>
    /// Obtém um livro pelo ID.
    /// </summary>
    /// <param name="id">ID do livro.</param>
    /// <response code="200">Livro encontrado.</response>
    /// <response code="404">Livro não encontrado.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Livro), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult ObterPorId(int id)
    {
        var livro = _repo.ObterLivroPorId(id);
        if (livro == null)
            return NotFound(new { mensagem = $"Livro com ID {id} não encontrado." });

        return Ok(livro);
    }

    /// <summary>
    /// Busca livros com filtros opcionais.
    /// </summary>
    /// <param name="titulo">Título do livro.</param>
    /// <param name="genero">Gênero do livro.</param>
    /// <param name="autorId">ID do autor.</param>
    /// <response code="200">Lista de livros filtrados.</response>
    [HttpGet("buscar")]
    [ProducesResponseType(typeof(List<Livro>), StatusCodes.Status200OK)]
    public IActionResult Buscar([FromQuery] string? titulo, [FromQuery] string? genero, [FromQuery] int? autorId)
    {
        var resultado = _repo.BuscarLivros(titulo, genero, autorId);
        return Ok(resultado);
    }

    /// <summary>
    /// Cria um novo livro.
    /// </summary>
    /// <param name="livro">Dados do livro.</param>
    /// <response code="201">Livro criado.</response>
    /// <response code="400">Dados inválidos.</response>
    [HttpPost]
    [ProducesResponseType(typeof(Livro), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult Criar([FromBody] Livro livro)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var criado = _repo.CriarLivro(livro);
        return CreatedAtAction(nameof(ObterPorId), new { id = criado.Id }, criado);
    }

    /// <summary>
    /// Atualiza um livro existente.
    /// </summary>
    /// <param name="id">ID do livro.</param>
    /// <param name="livro">Novos dados do livro.</param>
    /// <response code="204">Atualizado com sucesso.</response>
    /// <response code="404">Livro não encontrado.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Atualizar(int id, [FromBody] Livro livro)
    {
        if (!_repo.AtualizarLivro(id, livro))
            return NotFound(new { mensagem = $"Livro com ID {id} não encontrado." });

        return NoContent();
    }

    /// <summary>
    /// Remove um livro.
    /// </summary>
    /// <param name="id">ID do livro.</param>
    /// <response code="204">Removido com sucesso.</response>
    /// <response code="404">Livro não encontrado.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Remover(int id)
    {
        if (!_repo.RemoverLivro(id))
            return NotFound(new { mensagem = $"Livro com ID {id} não encontrado." });

        return NoContent();
    }
}