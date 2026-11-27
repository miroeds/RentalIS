using Microsoft.EntityFrameworkCore;
using RentalIS.Models;
using System.IO;

namespace RentalIS
{
    public class AppDbContext : DbContext
    {
        // Таблицы в базе данных
        public DbSet<User> Users { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Contract> Contracts { get; set; }
        public DbSet<Payment> Payments { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Создаем файл базы данных rental.db рядом с программой
            string dbPath = Path.Combine(Directory.GetCurrentDirectory(), "rental.db");
            optionsBuilder.UseSqlite($"Data Source={dbPath}");
        }
    }
}