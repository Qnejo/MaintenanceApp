using MaintenanceApp.Data.Models;


namespace MaintenanceApp.Services
{
    public class MaintenanceService
    {
        private readonly DataService _dataService;

        public MaintenanceService(DataService dataService)
        {
            _dataService = dataService;
        }
        public MaintenancePlan? CreateNextMaintenancePlan(MaintenancePlan currentPlan)
        {
            if (currentPlan.Periodicity == "Нет")
            {
                return null; // Нет следующего плана
            }

            var newPlan = new MaintenancePlan
            {
                EquipmentId = currentPlan.EquipmentId,
                MaintenanceType = currentPlan.MaintenanceType,
                Periodicity = currentPlan.Periodicity,
                Status = "Запланировано",
                ResponsibleId = currentPlan.ResponsibleId,
                Description = currentPlan.Description,
                Cost = currentPlan.Cost,
                CreatedAt = DateTime.Now,
                UserId = currentPlan.UserId
            };

            newPlan.PlannedDate = currentPlan.PlannedDate switch
            {
                _ when currentPlan.Periodicity.Contains("Ежедневно") => currentPlan.PlannedDate.AddDays(1),
                _ when currentPlan.Periodicity.Contains("Еженедельно") => currentPlan.PlannedDate.AddDays(7),
                _ when currentPlan.Periodicity.Contains("Ежемесячно") => currentPlan.PlannedDate.AddMonths(1),
                _ when currentPlan.Periodicity.Contains("Ежегодно") => currentPlan.PlannedDate.AddYears(1),
                _ => throw new InvalidOperationException("Неизвестная периодичность")

            };
            return newPlan;
        }


        public async Task CompleteMaintenancePlanAsync(MaintenancePlan plan)
        {
            plan.Status = "Выполнено";
            plan.CompletedDate = DateTime.Now;
            await _dataService.UpdateMaintenancePlanAsync(plan);

            var nextPlan = CreateNextMaintenancePlan(plan);
            if (nextPlan != null)
            {
                await _dataService.AddMaintenancePlanAsync(nextPlan);
            }
        }

        public async Task CancelMaintenancePlanAsync(MaintenancePlan plan)
        {
            plan.Status = "Отменено";
            plan.CanceledDate = DateTime.Now;
            await _dataService.UpdateMaintenancePlanAsync(plan);
        }
    }
}
