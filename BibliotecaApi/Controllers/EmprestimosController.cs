[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[Tags("Empréstimos")]
public class EmprestimosController : ControllerBase
{
    private readonly BibliotecaRepository _repo;

    public EmprestimosController(BibliotecaRepository repo) => _repo = repo;

    /// <summary>
    /// Lista todos os empréstimos realizados.
    /// </summary>
    /// <response code="200">Lista de empréstimos.</response>
    [HttpGet]
    [ProducesResponseType(typeof(List<Emprestimo>), StatusCodes.Status200OK)]
    public IActionResult ObterTodos()
    {
        return Ok(_repo.ObterEmprestimos());
    }

    /// <summary>
    /// Obtém um empréstimo pelo ID.
    /// </summary>
    /// <param name="id">ID do empréstimo.</param>
    /// <response code="200">Empréstimo encontrado.</response>
    /// <response code="404">Empréstimo não encontrado.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Emprestimo), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult ObterPorId(int id)
    {
        var emp = _repo.ObterEmprestimoPorId(id);
        if (emp == null)
            return NotFound(new { mensagem = $"Empréstimo com ID {id} não encontrado." });

        return Ok(emp);
    }

    /// <summary>
    /// Realiza um novo empréstimo de livro.
    /// </summary>
    /// <remarks>
    /// O livro deve estar disponível (não emprestado).
    /// O prazo padrão de devolução é de 14 dias.
    ///
    /// Exemplo de requisição:
    ///
    /// POST /api/emprestimos
    /// {
    ///     "livroId": 1,
    ///     "nomeUsuario": "João Silva"
    /// }
    /// </remarks>
    /// <param name="emprestimo">Dados do empréstimo.</param>
    /// <response code="201">Empréstimo realizado.</response>
    /// <response code="400">Dados inválidos.</response>
    /// <response code="409">Livro já emprestado.</response>
    [HttpPost]
    [ProducesResponseType(typeof(Emprestimo), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult Criar([FromBody] Emprestimo emprestimo)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var criado = _repo.CriarEmprestimo(emprestimo);
            return CreatedAtAction(nameof(ObterPorId), new { id = criado.Id }, criado);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensagem = ex.Message });
        }
    }

    /// <summary>
    /// Registra a devolução de um livro.
    /// </summary>
    /// <param name="id">ID do empréstimo.</param>
    /// <response code="200">Livro devolvido com sucesso.</response>
    /// <response code="404">Empréstimo não encontrado.</response>
    [HttpPatch("{id:int}/devolver")]
    [ProducesResponseType(typeof(Emprestimo), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Devolver(int id)
    {
        var emp = _repo.DevolverLivro(id);
        if (emp == null)
            return NotFound(new { mensagem = $"Empréstimo com ID {id} não encontrado." });

        return Ok(emp);
    }
}