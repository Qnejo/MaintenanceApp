using Microsoft.EntityFrameworkCore;
using MaintenanceApp.Data.Database;
using MaintenanceApp.Data.Models;

namespace MaintenanceApp.Services
{
    public class DataService
    {
        private readonly AppDbContext _context;
        private bool _isInitialized = false;
        private readonly SemaphoreSlim _initLock = new SemaphoreSlim(1, 1);

        public DataService()
        {
            _context = new AppDbContext();
        }

        public void EnsureDatabaseCreated()
        {
            try
            {
                Console.WriteLine("Проверка/создание БД...");

                // Синхронное создание БД
                _context.Database.EnsureCreated();

                // Добавляем тестовые данные, если их нет
                DbInitializer.Initialize(_context);

                Console.WriteLine("БД готова к работе");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка создания БД: {ex.Message}");
                throw; // Пробрасываем ошибку дальше
            }
        }

        // ========== ОБОРУДОВАНИЕ ==========

        // Получить всё оборудование
        public async Task<List<Equipment>> GetEquipmentsAsync()
        {
            return await _context.Equipment.ToListAsync();
        }

        // Получить одно оборудование по ID
        public async Task<Equipment?> GetEquipmentByIdAsync(int id)
        {
            return await _context.Equipment.FindAsync(id);
        }

        // Добавить новое оборудование
        public async Task AddEquipmentAsync(Equipment equipment)
        {
            await _context.Equipment.AddAsync(equipment);
            await _context.SaveChangesAsync();
        }

        // Обновить оборудование
        public async Task UpdateEquipmentAsync(Equipment equipment)
        {
            _context.Equipment.Update(equipment);
            await _context.SaveChangesAsync();
        }

        // Удалить оборудование
        public async Task DeleteEquipmentAsync(Equipment equipment)
        {
            _context.Equipment.Remove(equipment);
            await _context.SaveChangesAsync();
        }

        // ========== ПЛАНОВОЕ ТО ==========

        public async Task<List<MaintenancePlan>> GetMaintenancePlansAsync()
        {
            return await _context.MaintenancePlans
            .Include(mp => mp.Equipment) // Подгружаем связанное оборудование
            .Include(mp => mp.Responsible) // Подгружаем ответственного пользователя
            .ToListAsync();
        }

        public async Task<MaintenancePlan?> GetMaintenancePlanByIdAsync(int id)
        {
            return await _context.MaintenancePlans
                .Include(mp => mp.Equipment) // Подгружаем связанное оборудование
                .Include(mp => mp.Responsible) // Подгружаем ответственного пользователя
                .FirstOrDefaultAsync(mp => mp.Id == id);
        }

        public async Task AddMaintenancePlanAsync(MaintenancePlan plan)
        {
            await _context.MaintenancePlans.AddAsync(plan);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateMaintenancePlanAsync(MaintenancePlan plan)
        {
            var existing = await _context.MaintenancePlans.FindAsync(plan.Id);
            if (existing != null)
            {
                // Сохраняем оригинальную дату создания
                plan.CreatedAt = existing.CreatedAt;

                // Устанавливаем дату обновления
                plan.UpdatedAt = DateTime.Now;

                _context.Entry(existing).CurrentValues.SetValues(plan);
                await _context.SaveChangesAsync();
            }

        }

        public async Task DeleteMaintenancePlanAsync(int id)
        {
            var plan = await _context.MaintenancePlans.FindAsync(id);
            if (plan != null)
            {
                _context.MaintenancePlans.Remove(plan);
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteMaintenancePlanAsync(MaintenancePlan plan)
        {
            _context.MaintenancePlans.Remove(plan);
            await _context.SaveChangesAsync();
        }

        // ========== ПОЛЬЗОВАТЕЛИ ==========

        public async Task<List<User>> GetUsersAsync()
        {
            return await _context.Users.ToListAsync();
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            return await _context.Users.FindAsync(id);
        }

        public async Task<User?> GetUserByUsernameAsync(string username)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
        }

        public async Task AddUserAsync(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateUserAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteUserAsync(User user)
        {
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
        }

    }
}