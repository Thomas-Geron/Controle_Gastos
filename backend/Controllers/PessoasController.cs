using Backend.Data;
using Backend.DTOs;
using Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers;

/// <summary>
/// Controller responsável pelo cadastro de pessoas.
/// Um controller no ASP.NET agrupa endpoints relacionados
/// (equivalente a um APIRouter do FastAPI).
///
/// [ApiController] ativa comportamentos automáticos, como validar os DTOs
/// e retornar 400 quando a validação falha.
/// [Route("api/[controller]")] define a rota base: "PessoasController"
/// vira "api/pessoas".
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class PessoasController : ControllerBase
{
    private readonly AppDbContext _context;

    /// <summary>
    /// O AppDbContext chega aqui por INJEÇÃO DE DEPENDÊNCIA:
    /// o ASP.NET cria e entrega uma instância automaticamente a cada requisição
    /// (registrado no Program.cs com AddDbContext). Equivale ao Depends(get_db)
    /// do FastAPI.
    /// </summary>
    public PessoasController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// GET /api/pessoas — Lista todas as pessoas cadastradas.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<PessoaResponseDto>>> Listar()
    {
        // LINQ: a "query language" do C#. O Select projeta cada entidade
        // no DTO de resposta (como uma list comprehension do Python,
        // mas traduzida para SQL pelo EF Core).
        var pessoas = await _context.Pessoas
            .Select(p => new PessoaResponseDto
            {
                Id = p.Id,
                Nome = p.Nome,
                Idade = p.Idade
            })
            .ToListAsync(); // Executa a query no banco de forma assíncrona

        return Ok(pessoas); // HTTP 200 com o JSON da lista
    }

    /// <summary>
    /// GET /api/pessoas/{id} — Busca uma pessoa pelo Id.
    /// Usado também como referência do CreatedAtAction no POST.
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<PessoaResponseDto>> BuscarPorId(int id)
    {
        var pessoa = await _context.Pessoas.FindAsync(id);

        if (pessoa is null)
            return NotFound(new { mensagem = $"Pessoa com id {id} não encontrada." });

        return Ok(new PessoaResponseDto { Id = pessoa.Id, Nome = pessoa.Nome, Idade = pessoa.Idade });
    }

    /// <summary>
    /// POST /api/pessoas — Cria uma nova pessoa.
    /// O corpo JSON é desserializado e validado automaticamente no DTO.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<PessoaResponseDto>> Criar(PessoaCreateDto dto)
    {
        var pessoa = new Pessoa
        {
            Nome = dto.Nome.Trim(), // Remove espaços acidentais nas pontas
            Idade = dto.Idade
            // O Id NÃO é definido aqui: o banco gera automaticamente
        };

        _context.Pessoas.Add(pessoa);
        await _context.SaveChangesAsync(); // Persiste (INSERT) — o Id é preenchido aqui

        var resposta = new PessoaResponseDto { Id = pessoa.Id, Nome = pessoa.Nome, Idade = pessoa.Idade };

        // HTTP 201 Created + header "Location" apontando para GET /api/pessoas/{id}
        // (boa prática REST para criação de recursos)
        return CreatedAtAction(nameof(BuscarPorId), new { id = pessoa.Id }, resposta);
    }

    /// <summary>
    /// DELETE /api/pessoas/{id} — Remove uma pessoa.
    /// REGRA DO DESAFIO: as transações da pessoa também são apagadas.
    /// Isso acontece automaticamente pelo DELETE CASCADE configurado
    /// no AppDbContext (OnDelete(DeleteBehavior.Cascade)).
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Deletar(int id)
    {
        var pessoa = await _context.Pessoas.FindAsync(id);

        if (pessoa is null)
            return NotFound(new { mensagem = $"Pessoa com id {id} não encontrada." });

        _context.Pessoas.Remove(pessoa);
        await _context.SaveChangesAsync(); // O banco apaga a pessoa E suas transações

        return NoContent(); // HTTP 204: sucesso, sem corpo de resposta
    }
}
