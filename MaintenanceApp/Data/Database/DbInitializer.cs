using MaintenanceApp.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace MaintenanceApp.Data.Database
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(AppDbContext context)
        {
            await context.Database.EnsureCreatedAsync();

            if (!await context.Equipment.AnyAsync())
            {
                var equipments = GetTestEquipments(context);
                await context.Equipment.AddRangeAsync(equipments);
                await context.SaveChangesAsync();
            }
        }

        private static List<Equipment> GetTestEquipments(AppDbContext context)
        {
            // Добавляем тестовые данные (только при первом запуске)
            var testEquipment = new List<Equipment>
            {
                new Equipment
                {
                    Name = "Компрессор",
                    InventoryNumber = "INV-001",
                    Location = "Цех 1",
                    Status = "Работает",
                    Manufacturer = "Atlas Copco",
                    Model = "GA 11",
                    SerialNumber = "SN123456",
                    Description = "Поршневой компрессор для сжатия воздуха.",
                    PastMaintenanceDate = DateTime.Now.AddMonths(-3),
                    NextMaintenanceDate = DateTime.Now.AddMonths(3),
                    PurchaseDate = DateTime.Now.AddYears(-2),
                    PurchaseCost = 50000m
                },
                new Equipment
                {
                    Name = "Генератор",
                    InventoryNumber = "INV-002",
                    Location = "Цех 2",
                    Status = "В ремонте",
                    Manufacturer = "Cummins",
                    Model = "C15D5",
                    SerialNumber = "SN654321",
                    Description = "Дизельный генератор для резервного питания.",
                    PastMaintenanceDate = DateTime.Now.AddMonths(-6),
                    NextMaintenanceDate = DateTime.Now.AddMonths(6),
                    PurchaseDate = DateTime.Now.AddYears(-3),
                    PurchaseCost = 150000m
                }
            };

            return testEquipment;
        }
        
    }
}
