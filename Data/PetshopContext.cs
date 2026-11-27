using Microsoft.EntityFrameworkCore;
using petshop.Models;

namespace petshop.Data
{
    public class PetshopContext : DbContext
    {
        public PetshopContext(DbContextOptions<PetshopContext> options) : base(options) { }

        public DbSet<Tutor> Tutores => Set<Tutor>();
        public DbSet<Animal> Animais => Set<Animal>();
        public DbSet<Servico> Servicos => Set<Servico>();
        public DbSet<Profissional> Profissionais => Set<Profissional>();
        public DbSet<Agendamento> Agendamentos => Set<Agendamento>();
        public DbSet<Atendimento> Atendimentos => Set<Atendimento>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Tutor>(e =>
            {
                e.ToTable("Tutores");
                e.HasKey(t => t.Id);
                e.Property(t => t.Nome).IsRequired().HasMaxLength(120);
                e.Property(t => t.Email).IsRequired().HasMaxLength(150);
                e.Property(t => t.Telefone).IsRequired().HasMaxLength(20);
                e.Property(t => t.CPF).IsRequired().HasMaxLength(14);
            });
            modelBuilder.Entity<Animal>(e =>
            {
                e.ToTable("Animais");
                e.HasKey(a => a.Id);
                e.Property(a => a.Nome).IsRequired().HasMaxLength(80);
                e.Property(a => a.Especie).IsRequired().HasMaxLength(50);
                e.Property(a => a.Raca).HasMaxLength(80);
                e.Property(a => a.Porte).HasMaxLength(20);

                e.HasOne(a => a.Tutor)
                 .WithMany(t => t.Animais)
                 .HasForeignKey(a => a.TutorId)
                 .OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity<Servico>(e =>
            {
                e.ToTable("Servicos");
                e.HasKey(s => s.Id);
                e.Property(s => s.Nome).IsRequired().HasMaxLength(100);
                e.Property(s => s.Descricao).HasMaxLength(500);
                e.Property(s => s.Preco).IsRequired().HasPrecision(10, 2);
                e.Property(s => s.DuracaoMinutos).IsRequired();
            });
            modelBuilder.Entity<Profissional>(e =>
            {
                e.ToTable("Profissionais");
                e.HasKey(p => p.Id);
                e.Property(p => p.Nome).IsRequired().HasMaxLength(120);
                e.Property(p => p.Especialidade).HasMaxLength(100);
                e.Property(p => p.Telefone).HasMaxLength(20);
            });
            modelBuilder.Entity<Agendamento>(e =>
            {
                e.ToTable("Agendamentos");
                e.HasKey(a => a.Id);
                e.Property(a => a.DataHora).IsRequired();
                e.Property(a => a.Status).IsRequired().HasMaxLength(20);
                e.Property(a => a.Observacoes).HasMaxLength(500);

                e.HasOne(a => a.Animal)
                 .WithMany(an => an.Agendamentos)
                 .HasForeignKey(a => a.AnimalId)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(a => a.Servico)
                 .WithMany(s => s.Agendamentos)
                 .HasForeignKey(a => a.ServicoId)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(a => a.Profissional)
                 .WithMany(p => p.Agendamentos)
                 .HasForeignKey(a => a.ProfissionalId)
                 .OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity<Atendimento>(e =>
            {
                e.ToTable("Atendimentos");
                e.HasKey(a => a.Id);
                e.Property(a => a.DataRealizacao).IsRequired();
                e.Property(a => a.Descricao).IsRequired().HasMaxLength(1000);
                e.Property(a => a.ValorCobrado).IsRequired().HasPrecision(10, 2);

                e.HasOne(a => a.Agendamento)
                 .WithOne(ag => ag.Atendimento)
                 .HasForeignKey<Atendimento>(a => a.AgendamentoId)
                 .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
