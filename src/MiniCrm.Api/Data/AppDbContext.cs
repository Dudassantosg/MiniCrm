using Microsoft.EntityFrameworkCore;
using MiniCrm.Api.Entities;

namespace MiniCrm.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Atendimento> Atendimentos => Set<Atendimento>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cliente>(entidade =>
        {
            entidade.ToTable("Clientes", tabela =>
                tabela.HasCheckConstraint("CK_Clientes_Status", "Status IN ('Ativo', 'Inativo')"));

            entidade.HasKey(c => c.Id);

            entidade.Property(c => c.NomeCompleto).IsRequired().HasMaxLength(150);
            entidade.Property(c => c.Email).IsRequired().HasMaxLength(150);
            entidade.Property(c => c.Telefone).IsRequired().HasMaxLength(20);
            entidade.Property(c => c.Empresa).HasMaxLength(100);
            entidade.Property(c => c.Status).IsRequired().HasMaxLength(10).HasConversion<string>();
            entidade.Property(c => c.DataCadastro).IsRequired();

            entidade.HasIndex(c => c.Email).IsUnique();
        });

        modelBuilder.Entity<Atendimento>(entidade =>
        {
            entidade.ToTable("Atendimentos", tabela =>
                tabela.HasCheckConstraint("CK_Atendimentos_TipoContato", "TipoContato IN ('Telefone', 'Email', 'Presencial')"));

            entidade.HasKey(a => a.Id);

            entidade.Property(a => a.Descricao).IsRequired().HasMaxLength(500);
            entidade.Property(a => a.DataContato).IsRequired();
            entidade.Property(a => a.TipoContato).IsRequired().HasMaxLength(20).HasConversion<string>();
            entidade.Property(a => a.Observacoes).HasMaxLength(1000);

            entidade.HasOne(a => a.Cliente)
                .WithMany(c => c.Atendimentos)
                .HasForeignKey(a => a.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
