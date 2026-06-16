using MaintenanceApp.Data.Models;

namespace MaintenanceApp.Data.Database
{
    public static class DbInitializer
    {
        public static void Initialize(AppDbContext context)
        {
            context.Database.EnsureCreated();

            // ===== ОБОРУДОВАНИЕ =====
            if (!context.Equipment.Any())
            {
                var equipments = new List<Equipment>
                {
                    new Equipment
                    {
                        Name = "Компрессор",
                        InventoryNumber = "INV-001",
                        Location = "Цех 1",
                        Status = "Работает",
                        Manufacturer = "Atlas Copco",
                        Model = "GA 11",
                        NextMaintenanceDate = DateTime.Now.AddMonths(3)
                    },
                    new Equipment
                    {
                        Name = "Генератор",
                        InventoryNumber = "INV-002",
                        Location = "Цех 2",
                        Status = "В ремонте",
                        Manufacturer = "Cummins",
                        Model = "C15D5",
                        NextMaintenanceDate = DateTime.Now.AddMonths(6)
                    }
                };
                context.Equipment.AddRange(equipments);
                context.SaveChanges();
            }

            // ===== ПОЛЬЗОВАТЕЛИ =====
            if (!context.Users.Any())
            {
                var users = new List<User>
                {
                    new User { Username = "admin", Email = "admin@email.com", Phone = "123456789", Password = "admin123", Department = "41", FullName = "Администратор", Role = "админ" },
                    new User { Username = "engineer", Email = "engineer@email.com", Phone = "987654321", Password = "engineer123", Department = "41", FullName = "Иванов Иван", Role = "инженер" },
                    new User { Username = "operator", Email = "operator@email.com", Phone = "456789123", Password = "operator123", Department = "41", FullName = "Петров Петр", Role = "оператор" }
                };
                context.Users.AddRange(users);
                context.SaveChanges();
            }
            
        }
    }
}