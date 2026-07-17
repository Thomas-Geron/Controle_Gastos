namespace Backend.Models;

/// <summary>
/// Entidade que representa uma pessoa no sistema.
/// O Entity Framework Core mapeia esta classe para uma tabela "Pessoas"
/// no banco de dados (conceito equivalente a um model do SQLAlchemy).
/// </summary>
public class Pessoa
{
    /// <summary>
    /// Identificador único da pessoa.
    /// Por convenção do EF Core, uma propriedade chamada "Id" do tipo int
    /// vira automaticamente chave primária com auto-incremento
    /// (o banco gera o valor sozinho a cada INSERT — requisito do desafio).
    /// </summary>
    public int Id { get; set; }

    /// <summary>Nome da pessoa.</summary>
    public string Nome { get; set; } = string.Empty;

    /// <summary>
    /// Idade da pessoa. Usada na regra de negócio:
    /// menores de 18 anos só podem cadastrar despesas.
    /// </summary>
    public int Idade { get; set; }

    /// <summary>
    /// Propriedade de navegação: lista de transações desta pessoa.
    /// Representa o relacionamento 1:N (uma pessoa possui várias transações).
    /// O EF Core usa esta propriedade para montar os JOINs e para
    /// configurar a deleção em cascata (ver AppDbContext).
    /// </summary>
    public List<Transacao> Transacoes { get; set; } = new();
}
