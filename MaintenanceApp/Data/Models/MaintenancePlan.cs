using MaintenanceApp.Services;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.Metrics;

namespace MaintenanceApp.Data.Models
{
    public class MaintenancePlan
    {
        [Key]
        public int Id { get; set; }
        public int EquipmentId { get; set; }

        // Связь с пользователем, который создал план ТО
        // Это поле может быть null, если план ТО был создан автоматически или без указания пользователя
        public int? UserId { get; set; }

        [Required(ErrorMessage = "Тип ТО обязателен")]
        [Display(Name = "Тип ТО")]
        public string MaintenanceType { get; set; }

        [Display(Name = "Периодичность")]
        public string Periodicity { get; set; } = "Нет";

        [Required(ErrorMessage = "Плановая дата обязательна")]
        [Display(Name = "Плановая дата")]
        public DateTime PlannedDate { get; set; }

        [Required(ErrorMessage = "Время выполнения обязательно")]
        [Display(Name = "Время выполнения")]
        public TimeSpan LeadTime { get; set; }

        [Required(ErrorMessage = "Статус обязателен")]
        [Display(Name = "Статус")]
        public string Status { get; set; } = "Запланировано";

        [Required(ErrorMessage = "Ответственный обязателен")]
        [Display(Name = "Ответственный")]
        public int ResponsibleId { get; set; }

        [Display(Name = "Описание работ")]
        public string? Description { get; set; }

        [Display(Name = "Дата создания")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Display(Name = "Дата обновления")]
        public DateTime? UpdatedAt { get; set; }

        [Display(Name = "Дата выполнения")]
        public DateTime? CompletedDate { get; set; }

        [Display(Name = "Дата отмены")]
        public DateTime? CanceledDate { get; set; }

        [Display(Name = "Выполненные работы")]
        public string? WorkPerformed { get; set; }

        [Display(Name = "Стоимость")]
        [DataType(DataType.Currency)]
        public decimal? Cost { get; set; }

        // Навигационное свойство для связи с ответственным пользователем
        [ForeignKey("ResponsibleId")]
        public virtual User? Responsible { get; set; }

        // Навигационное свойство для связи с пользователем
        [ForeignKey("UserId")]
        public virtual User? User { get; set; }

        // Навигационное свойство для связи с оборудованием
        [ForeignKey("EquipmentId")]
        public virtual Equipment? Equipment { get; set; }

        [NotMapped]
        public string DisplayName => $"{Equipment?.Name} - {MaintenanceType}";

        public static List<string> Statuses { get; } = new() { "Запланировано", "Выполняется", "Отменено" };
    }

}