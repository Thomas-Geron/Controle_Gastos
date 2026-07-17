using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Data;

/// <summary>
/// O DbContext é a peça central do Entity Framework Core:
/// representa a "sessão" com o banco de dados e expõe as tabelas
/// como coleções tipadas (DbSet). Papel equivalente ao engine + session
/// do SQLAlchemy, tudo em um só lugar.
/// </summary>
public class AppDbContext : DbContext
{
    // O construtor recebe as opções (string de conexão etc.) via
    // injeção de dependência — configurado no Program.cs.
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    /// <summary>Tabela de pessoas. Permite consultas como _context.Pessoas.ToListAsync().</summary>
    public DbSet<Pessoa> Pessoas => Set<Pessoa>();

    /// <summary>Tabela de transações.</summary>
    public DbSet<Transacao> Transacoes => Set<Transacao>();

    /// <summary>
    /// Configuração fina do mapeamento objeto-relacional.
    /// Aqui definimos o relacionamento e a REGRA DE NEGÓCIO do desafio:
    /// ao deletar uma pessoa, todas as suas transações são apagadas.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Transacao>()
            .HasOne(t => t.Pessoa)          // Cada transação tem UMA pessoa...
            .WithMany(p => p.Transacoes)    // ...e cada pessoa tem VÁRIAS transações (1:N)
            .HasForeignKey(t => t.PessoaId) // FK explícita
            .IsRequired()                   // FK obrigatória: transação órfã não existe
            .OnDelete(DeleteBehavior.Cascade); // DELETE em cascata (requisito do desafio):
                                               // o próprio banco apaga as transações
                                               // quando a pessoa é removida.

        // Define precisão do valor monetário: até 18 dígitos, 2 casas decimais.
        modelBuilder.Entity<Transacao>()
            .Property(t => t.Valor)
            .HasPrecision(18, 2);
    }
}
