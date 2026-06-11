using Microsoft.EntityFrameworkCore;
using MaintenanceApp.Data.Models;
using System.Diagnostics;

namespace MaintenanceApp.Data.Database
{
    public class AppDbContext : DbContext
    {
        // Эти свойства = таблицы в БД
        public DbSet<Equipment> Equipment { get; set; }
        public DbSet<MaintenancePlan> MaintenancePlans { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Report> Reports { get; set; }

        // Путь к файлу БД
        private readonly string _dbPath;

        public AppDbContext()
        {
            // Папка для данных приложения
            var dbFolder = Path.Combine(FileSystem.AppDataDirectory, "DataBase");
            if (!Directory.Exists(dbFolder))
                Directory.CreateDirectory(dbFolder);
            _dbPath = Path.Combine(dbFolder, "maintenance_app.db");
            Debug.WriteLine(_dbPath);
        }

        // Настройка подключения к БД
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite($"Filename={_dbPath}");
        }

        // Дополнительные настройки (индексы, уникальность)
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Инвентарный номер должен быть уникальным
            modelBuilder.Entity<Equipment>()
                .HasIndex(e => e.InventoryNumber)
                .IsUnique();
        }
    }
}
