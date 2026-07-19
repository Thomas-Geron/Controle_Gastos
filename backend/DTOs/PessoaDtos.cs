using System.ComponentModel.DataAnnotations;

namespace Backend.DTOs;


/// <summary>
/// Dados necessários para CRIAR uma pessoa.
/// Os atributos entre colchetes ([Required], [Range]...) são validações
/// automáticas: se falharem, o ASP.NET retorna 400 Bad Request sozinho,
/// antes mesmo de o código do controller executar.
/// </summary>
public class PessoaCreateDto
{
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [MaxLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Range(0, 150, ErrorMessage = "A idade deve estar entre 0 e 150 anos.")]
    public int Idade { get; set; }
}

/// <summary>
/// Formato de RESPOSTA ao listar/retornar pessoas.
/// </summary>
public class PessoaResponseDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public int Idade { get; set; }
}
