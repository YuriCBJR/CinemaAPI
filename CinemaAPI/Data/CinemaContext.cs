using CinemaAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaAPI.Data;

public class CinemaContext : DbContext
{
    public CinemaContext(DbContextOptions<CinemaContext> options) : base(options)
    {
    }
    public DbSet<Filme> Filmes => Set<Filme>();
    public DbSet<Sala> Salas => Set<Sala>();
    public DbSet<Cadeira> Cadeiras => Set<Cadeira>();
    public DbSet<Sessao> Sessoes => Set<Sessao>();
    public DbSet<SessaoCadeira> SessoesCadeiras => Set<SessaoCadeira>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Ingresso> Ingressos => Set<Ingresso>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuração de Precisão para Valores Monetários
        modelBuilder.Entity<Sessao>()
            .Property(s => s.Preco)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Ingresso>()
            .Property(i => i.ValorPago)
            .HasPrecision(18, 2);

        // Índice Único (impede cadeira duplicada na mesma sessão)
        modelBuilder.Entity<SessaoCadeira>()
            .HasIndex(sc => new { sc.SessaoId, sc.CadeiraId })
            .IsUnique();

        // --- RESOLUÇÃO DO ERRO DE MÚLTIPLOS CAMINHOS EM CASCATA --- //

        // Mudar DeleteBehavior de SessaoCadeira para Restrict/NoAction
        modelBuilder.Entity<SessaoCadeira>()
            .HasOne(sc => sc.Sessao)
            .WithMany(s => s.SessoesCadeiras)
            .HasForeignKey(sc => sc.SessaoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<SessaoCadeira>()
            .HasOne(sc => sc.Cadeira)
            .WithMany()
            .HasForeignKey(sc => sc.CadeiraId)
            .OnDelete(DeleteBehavior.Restrict);

        // Evita conflito em cascata no Ingresso caso apague um Usuario ou SessaoCadeira
        modelBuilder.Entity<Ingresso>()
            .HasOne(i => i.SessaoCadeira)
            .WithMany()
            .HasForeignKey(i => i.SessaoCadeiraId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

