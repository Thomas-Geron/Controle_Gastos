using Backend.Data;
using Backend.DTOs;
using Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers;

/// <summary>
/// Controller da consulta de totais (requisito do desafio):
/// lista todas as pessoas com total de receitas, despesas e saldo,
/// e ao final o total geral consolidado.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class TotaisController : ControllerBase
{
    private readonly AppDbContext _context;

    public TotaisController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// GET /api/totais — Retorna os totais por pessoa + total geral.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<TotaisResponseDto>> Consultar()
    {
        // Para cada pessoa, somamos as transações filtradas por tipo.
        // O EF Core traduz este LINQ para SQL com agregação (SUM + GROUP),
        // ou seja, o cálculo acontece no banco — não carregamos todas as
        // transações para a memória.
        //
        // Observação: pessoas SEM transações também aparecem na lista
        // (com totais zerados), pois partimos da tabela Pessoas.
        var totaisPorPessoa = await _context.Pessoas
            .Select(p => new TotalPessoaDto
            {
                PessoaId = p.Id,
                Nome = p.Nome,
                TotalReceitas = p.Transacoes
                    .Where(t => t.Tipo == TipoTransacao.Receita)
                    .Sum(t => (decimal?)t.Valor) ?? 0, // "?? 0": Sum de lista vazia retorna null no SQL
                TotalDespesas = p.Transacoes
                    .Where(t => t.Tipo == TipoTransacao.Despesa)
                    .Sum(t => (decimal?)t.Valor) ?? 0
            })
            .ToListAsync();

        // Total geral = soma dos totais individuais (feito em memória,
        // pois a lista por pessoa já foi materializada acima).
        var resposta = new TotaisResponseDto
        {
            Pessoas = totaisPorPessoa,
            TotalGeralReceitas = totaisPorPessoa.Sum(t => t.TotalReceitas),
            TotalGeralDespesas = totaisPorPessoa.Sum(t => t.TotalDespesas)
            // SaldoLiquidoGeral é uma propriedade calculada no DTO
        };

        return Ok(resposta);
    }
}
