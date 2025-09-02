using Microsoft.EntityFrameworkCore;
using FinancePlay.API.Models;

namespace FinancePlay.API.Data
{
    public class FinancePlayDbContext : DbContext
    {
        public FinancePlayDbContext(DbContextOptions<FinancePlayDbContext> options) : base(options) { }

        public DbSet<Usuario> Usuarios => Set<Usuario>();
        public DbSet<Transacao> Transacoes => Set<Transacao>();
        public DbSet<Meta> Metas => Set<Meta>();
        public DbSet<Conquista> Conquistas => Set<Conquista>();
        public DbSet<UsuarioConquista> UsuarioConquistas => Set<UsuarioConquista>();
        public DbSet<Extrato> Extratos => Set<Extrato>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.CodigoUsuario).IsUnique();
            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.Email).IsUnique();
            modelBuilder.Entity<Extrato>()
                .HasIndex(e => e.CodigoExtrato).IsUnique();
            modelBuilder.Entity<Transacao>()
                .HasIndex(t => t.CodigoTransacao).IsUnique();
        }
    }
}