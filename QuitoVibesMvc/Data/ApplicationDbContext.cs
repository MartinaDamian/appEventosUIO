using Microsoft.EntityFrameworkCore;
using QuitoVibesMvc.Models;
using QuitoVibesMvc.Models.Entities;

namespace QuitoVibesMvc.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<EventoCultural> Eventos { get; set; } = null!;
        public DbSet<Provincia> Provincias { get; set; } = null!;
        public DbSet<Canton> Cantones { get; set; } = null!;
        public DbSet<Parroquia> Parroquias { get; set; } = null!;
        public DbSet<CategoriaPrincipal> CategoriasPrincipales { get; set; } = null!;
        public DbSet<Subcategoria> Subcategorias { get; set; } = null!;
        public DbSet<Organizador> Organizadores { get; set; } = null!;
        public DbSet<Amistad> Amistades { get; set; } = null!;
        public DbSet<Squad> Squads { get; set; } = null!;
        public DbSet<SquadMiembro> SquadMiembros { get; set; } = null!;
        public DbSet<CheckIn> CheckIns { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. User unique indexes
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(u => u.Username).IsUnique();
                entity.HasIndex(u => u.Email).IsUnique();
            });

            // 2. Organizador unique RUC index
            modelBuilder.Entity<Organizador>(entity =>
            {
                entity.HasIndex(o => o.Ruc).IsUnique();
            });

            // 3. Social Graph: Amistad self-referencing relationship configuration
            modelBuilder.Entity<Amistad>(entity =>
            {
                entity.HasOne(a => a.UsuarioSolicitante)
                      .WithMany(u => u.AmistadesIniciadas)
                      .HasForeignKey(a => a.UsuarioSolicitanteId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.UsuarioReceptor)
                      .WithMany(u => u.AmistadesRecibidas)
                      .HasForeignKey(a => a.UsuarioReceptorId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // 4. Squad & SquadMiembro
            modelBuilder.Entity<Squad>(entity =>
            {
                entity.HasOne(s => s.Creador)
                      .WithMany(u => u.SquadsCreados)
                      .HasForeignKey(s => s.CreadorId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<SquadMiembro>(entity =>
            {
                entity.HasOne(sm => sm.Squad)
                      .WithMany(s => s.Miembros)
                      .HasForeignKey(sm => sm.SquadId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(sm => sm.User)
                      .WithMany(u => u.SquadMembresias)
                      .HasForeignKey(sm => sm.UserId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(sm => new { sm.SquadId, sm.UserId }).IsUnique();
            });

            // 5. CheckIn relationships (Core 1: Collaborative Filtering junction)
            modelBuilder.Entity<CheckIn>(entity =>
            {
                entity.HasOne(c => c.User)
                      .WithMany(u => u.CheckIns)
                      .HasForeignKey(c => c.UserId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(c => c.Evento)
                      .WithMany(e => e.CheckIns)
                      .HasForeignKey(c => c.EventoId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(c => c.Squad)
                      .WithMany(s => s.CheckIns)
                      .HasForeignKey(c => c.SquadId)
                      .OnDelete(DeleteBehavior.SetNull);

                entity.HasIndex(c => c.CodigoQr).IsUnique();
            });

            // 6. Evento Cultural relationships & decimal precision
            modelBuilder.Entity<EventoCultural>(entity =>
            {
                entity.Property(e => e.Precio)
                      .HasColumnType("decimal(18,2)");

                entity.HasOne(e => e.Parroquia)
                      .WithMany(p => p.Eventos)
                      .HasForeignKey(e => e.ParroquiaId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Subcategoria)
                      .WithMany(s => s.Eventos)
                      .HasForeignKey(e => e.SubcategoriaId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Organizador)
                      .WithMany(o => o.Eventos)
                      .HasForeignKey(e => e.OrganizadorId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
