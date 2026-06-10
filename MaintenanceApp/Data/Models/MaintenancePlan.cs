namespace MaintenanceApp.Data.Models
{
    public class MaintenancePlan
    {
        public int Id { get; set; }
        public int EquipmentId { get; set; }          // Ссылка на оборудование
        public string EquipmentName { get; set; }     // Название (для быстрого отображения)
        public string MaintenanceType { get; set; }   // Тип: Ежемесячное, Квартальное, Годовое
        public DateTime PlannedDate { get; set; }     // Плановая дата
        public string Status { get; set; }            // Запланировано, Выполнено, Просрочено
        public string Responsible { get; set; }       // Ответственный
        public string Description { get; set; }       // Описание работ
        public DateTime CreatedAt { get; set; }       // Дата создания
        public DateTime? CompletedDate { get; set; }  // Дата выполнения
        public string WorkPerformed { get; set; }     // Что сделано (текст)
        public decimal Cost { get; set; }             // Стоимость ТО
        public string DisplayName => $"{EquipmentName} - {MaintenanceType}";
    }
}