using Microsoft.EntityFrameworkCore;
using OAIP_11LAB_Karimova;  // если папка Models есть
using System;

namespace OAIP_11LAB_Karimova
{
    public class AppDbContext : DbContext
    {
        public DbSet<Manager> Managers { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Deal> Deals { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=SalesManagerDb;Trusted_Connection=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ========== Manager ==========
            modelBuilder.Entity<Manager>(entity =>
            {
                entity.HasKey(m => m.Id);
                entity.Property(m => m.Id).ValueGeneratedOnAdd();
                entity.HasIndex(m => m.Email).IsUnique();

                entity.Property(m => m.FirstName).IsRequired().HasMaxLength(50);
                entity.Property(m => m.LastName).IsRequired().HasMaxLength(50);
                entity.Property(m => m.Email).IsRequired().HasMaxLength(100);
                entity.Property(m => m.Password).IsRequired().HasMaxLength(100);
                entity.Property(m => m.PhoneNumber).IsRequired().HasMaxLength(20);
                entity.Property(m => m.Department).IsRequired().HasMaxLength(100);
                entity.Property(m => m.Role).IsRequired().HasMaxLength(20);
                entity.Property(m => m.BirthDate).IsRequired();

                // CHECK-ограничения для даты рождения
                entity.ToTable(t => t.HasCheckConstraint("CK_Manager_BirthDate", "BirthDate <= GETDATE() AND BirthDate >= '1900-01-01'"));
            });

            // ========== Client ==========
            modelBuilder.Entity<Client>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Id).ValueGeneratedOnAdd();
                entity.HasIndex(c => c.Email).IsUnique();

                entity.Property(c => c.FullName).IsRequired().HasMaxLength(100);
                entity.Property(c => c.Email).IsRequired().HasMaxLength(100);
                entity.Property(c => c.Phone).IsRequired().HasMaxLength(20);
            });

            // ========== Deal ==========
            modelBuilder.Entity<Deal>(entity =>
            {
                entity.HasKey(d => d.Id);
                entity.Property(d => d.Id).ValueGeneratedOnAdd();

                entity.Property(d => d.Date).IsRequired();
                entity.Property(d => d.Amount).IsRequired().HasColumnType("decimal(18,2)");
                entity.Property(d => d.Status).IsRequired().HasMaxLength(50);

                // CHECK: сумма > 0
                entity.ToTable(t => t.HasCheckConstraint("CK_Deal_Amount", "Amount > 0 AND Amount <= 10000000"));

                // CHECK: дата не в будущем
                entity.ToTable(t => t.HasCheckConstraint("CK_Deal_Date", "Date <= GETDATE()"));

                // Связи
                entity.HasOne(d => d.Manager)
                      .WithMany(m => m.Deals)
                      .HasForeignKey(d => d.ManagerId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(d => d.Client)
                      .WithMany(c => c.Deals)
                      .HasForeignKey(d => d.ClientId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(d => d.Date);
                entity.HasIndex(d => d.Status);
            });
        }
    }
}