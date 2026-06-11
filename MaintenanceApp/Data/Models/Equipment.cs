using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MaintenanceApp.Data.Models
{
    public class Equipment
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Название обязательно")]
        [Display(Name = "Название")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Инвентарный номер обязателен")]
        [Display(Name = "Инвентарный номер")]
        public string InventoryNumber { get; set; }

        [Required(ErrorMessage = "Местоположение обязательно")]
        [Display(Name = "Местоположение")]
        public string Location { get; set; }

        [Required(ErrorMessage = "Статус обязателен")]
        [Display(Name = "Статус")]
        public string Status { get; set; } = "Работает";

        [Required(ErrorMessage = "Производитель обязателен")]
        [Display(Name = "Производитель")]
        public string Manufacturer { get; set; }

        // Модель может быть необязательной, так как не всегда есть точная модель
        [Display(Name = "Модель")]
        public string? Model { get; set; }

        // Серийный номер может быть необязательным, так как не всегда он есть или известен
        [Display(Name = "Серийный номер")]
        public string? SerialNumber { get; set; }

        // Описание может быть необязательным, так как не всегда есть подробная информация
        [Display(Name = "Описание")]
        public string? Description { get; set; }

        // Даты ТО и покупки могут быть необязательными, так как не всегда они известны или применимы
        [Display(Name = "Дата последнего ТО")]
        public DateTime? PastMaintenanceDate { get; set; }

        // Дата следующего ТО может быть необязательной, так как не всегда есть точный план ТО
        [Display(Name = "Дата следующего ТО")]
        public DateTime? NextMaintenanceDate { get; set; }

        // Дата покупки может быть необязательной, так как не всегда она известна или применима
        [Display(Name = "Дата покупки")]
        public DateTime? PurchaseDate { get; set; }

        // Стоимость покупки может быть необязательной, так как не всегда она известна или применима
        [Display(Name = "Стоимость покупки")]
        [DataType(DataType.Currency)]
        public decimal? PurchaseCost { get; set; }

        // QR код и токен могут быть необязательными, так как не всегда используется QR идентификация
        [Display(Name = "QR код")]
        public string? QrCode { get; set; }

        [Display(Name = "QR токен")]
        public string? QrToken { get; set; }

        [Display(Name = "Дата генерации QR")]
        public DateTime? QrGeneratedAt { get; set; }

        // Только для UI, не сохраняется в БД
        [NotMapped]
        public bool IsSelected { get; set; }

        [NotMapped]
        public string DisplayName => $"{Name} ({Model}) - {Location}";
    }
}