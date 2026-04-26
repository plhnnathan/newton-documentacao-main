using System.ComponentModel.DataAnnotations;

namespace BibliotecaApi.Models;

/// <summary>
/// Representa um empréstimo de livro realizado por um usuário.
/// </summary>
public class Emprestimo
{
    /// <summary>
    /// Identificador único do empréstimo.
    /// </summary>
    /// <example>1</example>
    public int Id { get; set; }

    /// <summary>
    /// ID do livro que está sendo emprestado.
    /// </summary>
    /// <example>10</example>
    [Required]
    public int LivroId { get; set; }

    /// <summary>
    /// Nome do usuário que realizou o empréstimo.
    /// </summary>
    /// <example>João Silva</example>
    [Required(ErrorMessage = "O nome do usuário é obrigatório.")]
    [StringLength(200)]
    public string NomeUsuario { get; set; } = string.Empty;

    /// <summary>
    /// Data em que o empréstimo foi realizado.
    /// </summary>
    /// <example>2025-01-01T10:00:00Z</example>
    public DateTime DataEmprestimo { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Data prevista para devolução do livro.
    /// </summary>
    /// <example>2025-01-15T10:00:00Z</example>
    public DateTime DataDevolucaoPrevista { get; set; } = DateTime.UtcNow.AddDays(14);

    /// <summary>
    /// Data em que o livro foi efetivamente devolvido.
    /// </summary>
    /// <example>2025-01-10T10:00:00Z</example>
    public DateTime? DataDevolucaoEfetiva { get; set; }

    /// <summary>
    /// Status atual do empréstimo.
    /// </summary>
    /// <example>Ativo</example>
    public StatusEmprestimo Status { get; set; } = StatusEmprestimo.Ativo;
}

/// <summary>
/// Define o status de um empréstimo.
/// </summary>
public enum StatusEmprestimo
{
    /// <summary>
    /// Empréstimo ativo (livro ainda não devolvido).
    /// </summary>
    Ativo,

    /// <summary>
    /// Livro já foi devolvido.
    /// </summary>
    Devolvido,

    /// <summary>
    /// Empréstimo em atraso.
    /// </summary>
    Atrasado
}