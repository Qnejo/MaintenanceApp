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

        public async Task InitializeAsync()
        {
            if (_isInitialized) return;

            await _initLock.WaitAsync();
            try
            {
                if (!_isInitialized)
                {
                    await _context.Database.EnsureCreatedAsync();
                    await DbInitializer.InitializeAsync(_context); // Сделайте Initialize асинхронным
                    _isInitialized = true;
                }
            }
            finally
            {
                _initLock.Release();
            }
        }

        // ========== ОБОРУДОВАНИЕ ==========

        // Получить всё оборудование
        public async Task<List<Equipment>> GetEquipmentsAsync()
        {
            await InitializeAsync();
            return await _context.Equipment.ToListAsync();
        }

        // Получить одно оборудование по ID
        public async Task<Equipment?> GetEquipmentByIdAsync(int id)
        {
            await InitializeAsync();
            return await _context.Equipment.FindAsync(id);
        }

        // Добавить новое оборудование
        public async Task AddEquipmentAsync(Equipment equipment)
        {
            await InitializeAsync();
            await _context.Equipment.AddAsync(equipment);
            await _context.SaveChangesAsync();
        }

        // Обновить оборудование
        public async Task UpdateEquipmentAsync(Equipment equipment)
        {
            await InitializeAsync();
            _context.Equipment.Update(equipment);
            await _context.SaveChangesAsync();
        }

        // Удалить оборудование
        public async Task DeleteEquipmentAsync(Equipment equipment)
        {
            await InitializeAsync();
            _context.Equipment.Remove(equipment);
            await _context.SaveChangesAsync();
        }

        // ========== ПЛАНОВОЕ ТО ==========

        public async Task<List<MaintenancePlan>> GetMaintenancePlansAsync()
        {
            await InitializeAsync();
            return await _context.MaintenancePlans
            .Include(mp => mp.Equipment) // Подгружаем связанное оборудование
            .Include(mp => mp.Responsible) // Подгружаем ответственного пользователя
            .ToListAsync();
        }

        public async Task<MaintenancePlan?> GetMaintenancePlanByIdAsync(int id)
        {
            await InitializeAsync();
            return await _context.MaintenancePlans
                .Include(mp => mp.Equipment) // Подгружаем связанное оборудование
                .Include(mp => mp.Responsible) // Подгружаем ответственного пользователя
                .FirstOrDefaultAsync(mp => mp.Id == id);
        }

        public async Task AddMaintenancePlanAsync(MaintenancePlan plan)
        {
            await InitializeAsync();
            await _context.MaintenancePlans.AddAsync(plan);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateMaintenancePlanAsync(MaintenancePlan plan)
        {
            await InitializeAsync();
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
            await InitializeAsync();
            var plan = await _context.MaintenancePlans.FindAsync(id);
            if (plan != null)
            {
                _context.MaintenancePlans.Remove(plan);
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteMaintenancePlanAsync(MaintenancePlan plan)
        {
            await InitializeAsync();
            _context.MaintenancePlans.Remove(plan);
            await _context.SaveChangesAsync();
        }

        // ========== ПОЛЬЗОВАТЕЛИ ==========

        public async Task<List<User>> GetUsersAsync()
        {
            await InitializeAsync();
            return await _context.Users.ToListAsync();
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            await InitializeAsync();
            return await _context.Users.FindAsync(id);
        }

        public async Task<User?> GetUserByUsernameAsync(string username)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
        }

        public async Task AddUserAsync(User user)
        {
            await InitializeAsync();
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateUserAsync(User user)
        {
            await InitializeAsync();
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteUserAsync(User user)
        {
            await InitializeAsync();
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
        }

    }
}