using Microsoft.EntityFrameworkCore;
using MaintenanceApp.Data.Database;
using MaintenanceApp.Data.Models;

namespace MaintenanceApp.Services
{
    public class DataService
    {
        private readonly AppDbContext _context;

        public DataService()
        {
            _context = new AppDbContext();
            // Создаём БД и добавляем тестовые данные
            DbInitializer.Initialize(_context);
        }

        // ========== ОБОРУДОВАНИЕ ==========

        // Получить всё оборудование
        public async Task<List<Equipment>> GetEquipmentAsync()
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
            return await _context.MaintenancePlans.ToListAsync();
        }

        public async Task AddMaintenancePlanAsync(MaintenancePlan plan)
        {
            await _context.MaintenancePlans.AddAsync(plan);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateMaintenancePlanAsync(MaintenancePlan plan)
        {
            _context.MaintenancePlans.Update(plan);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteMaintenancePlanAsync(MaintenancePlan plan)
        {
            _context.MaintenancePlans.Remove(plan);
            await _context.SaveChangesAsync();
        }
    }
}