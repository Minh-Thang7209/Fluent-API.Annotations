using Free_API.Annotations.Entities;
using Microsoft.EntityFrameworkCore;

namespace Free_API.Annotations
{
    public class AppDbContext : DbContext
    {
        DbSet<Film> Film { get; set; }
        DbSet<User> User { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlite("Data Source=Movie.db");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<User>(b =>
            {
                b.Property(u => u.UserName).HasColumnType("NVARCHAR").HasMaxLength(50);
                b.HasIndex(u => u.UserName).IsUnique();
                b.HasIndex(u => u.Email).IsUnique();
                b.ToTable(t =>
                {
                    t.HasCheckConstraint("CK_User_UserName", "length(UserName) > 0");
                    t.HasCheckConstraint("CK_Email", "[Email] LIKE '%@%'");
                });
            });

            modelBuilder.Entity<Film>(b =>
            {
                b.Property(f => f.Name).HasColumnType("NVARCHAR").HasMaxLength(50);
                b.HasIndex(f => f.Name).IsUnique();
                b.Property(f => f.AddDT).HasDefaultValueSql("CURRENT_TIMESTAMP");
                b.ToTable(t =>
                {
                    t.HasCheckConstraint("CK_Year", "[Year] > 0");
                });
            });
        }
    }
}
