using System.ComponentModel.DataAnnotations;
using Backend.Models;

namespace Backend.DTOs;

/// <summary>
/// Dados necessários para CRIAR uma transação.
/// </summary>
public class TransacaoCreateDto
{
    [Required(ErrorMessage = "A descrição é obrigatória.")]
    [MaxLength(200, ErrorMessage = "A descrição deve ter no máximo 200 caracteres.")]
    public string Descricao { get; set; } = string.Empty;

    /// <summary>
    /// O valor deve ser positivo — o "tipo" (despesa/receita) é quem define
    /// o sinal na hora de calcular o saldo. Aceitar valor negativo aqui
    /// permitiria burlar a regra do menor de idade (uma "despesa" de -100
    /// funcionaria como receita).
    /// </summary>
    [Range(0.01, double.MaxValue, ErrorMessage = "O valor deve ser maior que zero.")]
    public decimal Valor { get; set; }

    /// <summary>
    /// Tipo da transação. Graças ao JsonStringEnumConverter (Program.cs),
    /// o front pode enviar as strings "Despesa" ou "Receita".
    /// </summary>
    [Required]
    public TipoTransacao Tipo { get; set; }

    /// <summary>Id da pessoa dona da transação (deve existir no cadastro).</summary>
    [Required(ErrorMessage = "O identificador da pessoa é obrigatório.")]
    public int PessoaId { get; set; }
}

/// <summary>Formato de resposta ao listar transações.</summary>
public class TransacaoResponseDto
{
    public int Id { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public TipoTransacao Tipo { get; set; }
    public int PessoaId { get; set; }

    /// <summary>Nome da pessoa, incluído por conveniência para o front-end
    /// não precisar fazer uma segunda requisição só para exibir o nome.</summary>
    public string PessoaNome { get; set; } = string.Empty;
}

/// <summary>Totais (receitas, despesas e saldo) de uma pessoa.</summary>
public class TotalPessoaDto
{
    public int PessoaId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public decimal TotalReceitas { get; set; }
    public decimal TotalDespesas { get; set; }

    /// <summary>Saldo = receitas - despesas (calculado, não armazenado).</summary>
    public decimal Saldo => TotalReceitas - TotalDespesas;
}

/// <summary>
/// Resposta completa da consulta de totais:
/// a lista por pessoa + o total geral consolidado (requisito do desafio).
/// </summary>
public class TotaisResponseDto
{
    public List<TotalPessoaDto> Pessoas { get; set; } = new();
    public decimal TotalGeralReceitas { get; set; }
    public decimal TotalGeralDespesas { get; set; }
    public decimal SaldoLiquidoGeral => TotalGeralReceitas - TotalGeralDespesas;
}
