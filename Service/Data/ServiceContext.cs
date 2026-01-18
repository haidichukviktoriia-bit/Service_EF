using Microsoft.EntityFrameworkCore;
using Service.Models;

namespace Service.Data
{
    public class ServiceDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Status> Statuses { get; set; }
        public DbSet<Report> Reports { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=.\\SQLEXPRESS;Database=Service;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.Property(u => u.Username)
                      .HasMaxLength(30)
                      .IsRequired();

                entity.HasIndex(u => u.Username).IsUnique();

                entity.Property(u => u.Password)
                      .HasMaxLength(50)
                      .IsRequired();

                entity.Property(u => u.Name)
                      .HasMaxLength(50);

                entity.Property(u => u.Email)
                      .HasMaxLength(50)
                      .IsRequired();

                entity.HasCheckConstraint("CK_Users_Age", "Age BETWEEN 14 AND 110");
            });

            modelBuilder.Entity<Department>(entity =>
            {
                entity.Property(d => d.Name)
                      .HasMaxLength(50)
                      .IsRequired();
            });

            modelBuilder.Entity<Employee>(entity =>
            {
                entity.Property(e => e.FirstName).HasMaxLength(25);
                entity.Property(e => e.LastName).HasMaxLength(25);

                entity.HasCheckConstraint("CK_Employees_Age", "Age BETWEEN 18 AND 110");
            });

            modelBuilder.Entity<Category>(entity =>
            {
                entity.Property(c => c.Name)
                      .HasMaxLength(50)
                      .IsRequired();
            });

            modelBuilder.Entity<Status>(entity =>
            {
                entity.Property(s => s.Label)
                      .HasMaxLength(30)
                      .IsRequired();
            });

            modelBuilder.Entity<Report>(entity =>
            {
                entity.Property(r => r.Description)
                      .HasMaxLength(200)
                      .IsRequired();

                entity.Property(r => r.OpenDate).IsRequired();
            });
        }
    }
}
