using System;
using System.Collections.Generic;
using System.Text;

namespace MaintenanceApp.Data.Models
{
    public class Equipment
    {
        public int Id { get; set; }
        public string Name { get; set; }                   // Название
        public string InventoryNumber { get; set; }        // Инвентарный номер
        public string Location { get; set; }               // Местоположение (цех, участок)
        public string Status { get; set; }                 // Статус: Работает, В ремонте, Списан
        public string Manufacturer { get; set; }           // Производитель
        public string Model { get; set; }                  // Модель
        public string SerialNumber { get; set; }           // Серийный номер
        public string Description { get; set; }            // Описание
        public DateTime PastMaintenanceDate { get; set; }  // Дата последнего ТО
        public DateTime NextMaintenanceDate { get; set; }  // Дата следующего ТО
        public DateTime PurchaseDate { get; set; }         // Дата покупки
        public decimal PurchaseCost { get; set; }          // Стоимость покупки
        public bool IsSelected { get; set; }
        public string DisplayName => $"{Name} ({Model}) - {Location}";

        // QR-код для оборудования
        public string QrCode { get; set; } = string.Empty;      // Уникальный идентификатор для QR
        public string QrToken { get; set; } = string.Empty;     // Токен для защиты (опционально)
        public DateTime? QrGeneratedAt { get; set; }            // Дата генерации QR
    }

}
