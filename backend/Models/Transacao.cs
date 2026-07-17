namespace Backend.Models;

/// <summary>
/// Tipo da transação. Usar um enum (em vez de string livre) impede
/// valores inválidos como "recieta" — o compilador e a desserialização
/// do JSON só aceitam os dois valores definidos aqui.
/// </summary>
public enum TipoTransacao
{
    Despesa,
    Receita
}

/// <summary>
/// Entidade que representa uma transação financeira (despesa ou receita)
/// vinculada a uma pessoa.
/// </summary>
public class Transacao
{
    /// <summary>
    /// Identificador único, gerado automaticamente pelo banco
    /// (mesma convenção de chave primária explicada em Pessoa.cs).
    /// </summary>
    public int Id { get; set; }

    /// <summary>Descrição da transação (ex.: "Supermercado", "Salário").</summary>
    public string Descricao { get; set; } = string.Empty;

    /// <summary>
    /// Valor da transação. O tipo `decimal` é o correto para dinheiro em C#:
    /// diferente de float/double, ele não sofre erros de arredondamento binário
    /// (0.1 + 0.2 == 0.3 funciona com decimal).
    /// </summary>
    public decimal Valor { get; set; }

    /// <summary>Tipo da transação: Despesa ou Receita.</summary>
    public TipoTransacao Tipo { get; set; }

    /// <summary>
    /// Chave estrangeira: Id da pessoa dona desta transação.
    /// Por convenção do EF Core, "PessoaId" + a propriedade de navegação
    /// "Pessoa" abaixo são reconhecidos automaticamente como FK.
    /// </summary>
    public int PessoaId { get; set; }

    /// <summary>
    /// Propriedade de navegação para a pessoa dona da transação.
    /// É anulável (Pessoa?) apenas do ponto de vista do C#; no banco,
    /// a FK é obrigatória (configurado no AppDbContext).
    /// </summary>
    public Pessoa? Pessoa { get; set; }
}
