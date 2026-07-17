using Backend.Data;
using Backend.DTOs;
using Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers;

/// <summary>
/// Controller responsável pelo cadastro de transações.
/// Conforme o desafio: apenas criação e listagem (sem edição/deleção).
/// Concentra as duas regras de negócio mais importantes:
///   1. A pessoa informada deve existir;
///   2. Menores de 18 anos só podem cadastrar DESPESAS.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class TransacoesController : ControllerBase
{
    private readonly AppDbContext _context;

    public TransacoesController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// GET /api/transacoes — Lista todas as transações,
    /// incluindo o nome da pessoa para facilitar a exibição no front.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TransacaoResponseDto>>> Listar()
    {
        var transacoes = await _context.Transacoes
            // Include = eager loading (JOIN) da pessoa relacionada,
            // como o joinedload do SQLAlchemy.
            .Include(t => t.Pessoa)
            .Select(t => new TransacaoResponseDto
            {
                Id = t.Id,
                Descricao = t.Descricao,
                Valor = t.Valor,
                Tipo = t.Tipo,
                PessoaId = t.PessoaId,
                PessoaNome = t.Pessoa!.Nome // "!" = garantimos que não é nulo (FK obrigatória)
            })
            .ToListAsync();

        return Ok(transacoes);
    }

    /// <summary>
    /// GET /api/transacoes/{id} — Busca uma transação pelo Id
    /// (referenciado pelo CreatedAtAction do POST).
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<TransacaoResponseDto>> BuscarPorId(int id)
    {
        var t = await _context.Transacoes
            .Include(x => x.Pessoa)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (t is null)
            return NotFound(new { mensagem = $"Transação com id {id} não encontrada." });

        return Ok(new TransacaoResponseDto
        {
            Id = t.Id,
            Descricao = t.Descricao,
            Valor = t.Valor,
            Tipo = t.Tipo,
            PessoaId = t.PessoaId,
            PessoaNome = t.Pessoa!.Nome
        });
    }

    /// <summary>
    /// POST /api/transacoes — Cria uma nova transação.
    /// As validações de formato (valor > 0, descrição obrigatória)
    /// já foram aplicadas automaticamente pelo DTO. Aqui ficam as
    /// validações que dependem do BANCO (regras de negócio).
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<TransacaoResponseDto>> Criar(TransacaoCreateDto dto)
    {
        // REGRA 1: a pessoa informada precisa existir no cadastro.
        var pessoa = await _context.Pessoas.FindAsync(dto.PessoaId);
        if (pessoa is null)
            return NotFound(new { mensagem = $"Pessoa com id {dto.PessoaId} não encontrada." });

        // REGRA 2 (do desafio): menor de idade só pode cadastrar DESPESA.
        // Validar no BACK-END é essencial — validação apenas no front
        // pode ser burlada chamando a API diretamente.
        if (pessoa.Idade < 18 && dto.Tipo == TipoTransacao.Receita)
            return BadRequest(new
            {
                mensagem = "Pessoas menores de 18 anos podem cadastrar apenas despesas."
            });

        var transacao = new Transacao
        {
            Descricao = dto.Descricao.Trim(),
            Valor = dto.Valor,
            Tipo = dto.Tipo,
            PessoaId = dto.PessoaId
        };

        _context.Transacoes.Add(transacao);
        await _context.SaveChangesAsync();

        var resposta = new TransacaoResponseDto
        {
            Id = transacao.Id,
            Descricao = transacao.Descricao,
            Valor = transacao.Valor,
            Tipo = transacao.Tipo,
            PessoaId = transacao.PessoaId,
            PessoaNome = pessoa.Nome
        };

        return CreatedAtAction(nameof(BuscarPorId), new { id = transacao.Id }, resposta);
    }
}
