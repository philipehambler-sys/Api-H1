using Microsoft.EntityFrameworkCore;
using Uniaraxa.Domain.Entities;

namespace Uniaraxa.Infra.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Teacher> Teachers => Set<Teacher>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Teacher>(entity =>
            {
                entity.ToTable("Teacher");

                entity.HasKey(t => t.Id);

                entity.Property(t => t.Name)
                      .IsRequired()
                      .HasMaxLength(150);

                entity.Property(t => t.Email)
                      .IsRequired()
                      .HasMaxLength(150);

                entity.Property(t => t.UrlLattes)
                      .HasMaxLength(300);

                entity.Property(t => t.DataAdmissao)
                      .IsRequired();
            });
        }
    }
}
