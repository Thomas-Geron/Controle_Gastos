using System.ComponentModel.DataAnnotations;

namespace Backend.DTOs;

/*
 * DTO = Data Transfer Object.
 *
 * Por que não usar a entidade Pessoa diretamente nos endpoints?
 * 1. Segurança/controle: o cliente não deve enviar o Id (é gerado pelo banco)
 *    nem a lista de transações ao criar uma pessoa.
 * 2. Evita referência circular na serialização (Pessoa -> Transacoes -> Pessoa -> ...).
 * 3. Permite validar a entrada com DataAnnotations sem "sujar" a entidade.
 *
 * É o mesmo papel dos schemas do Pydantic no FastAPI: modelos de entrada/saída
 * separados dos modelos de banco.
 */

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

    [Range(0, 130, ErrorMessage = "A idade deve estar entre 0 e 130 anos.")]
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
