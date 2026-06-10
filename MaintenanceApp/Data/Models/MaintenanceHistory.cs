using System;
using System.Collections.Generic;
using System.Text;

namespace MaintenanceApp.Data.Models
{
    public class MaintenanceHistory
    {
        public int Id { get; set; }
        public int EquipmentId { get; set; }
        public string EquipmentName { get; set; }
        public string MaintenanceType { get; set; }
        public DateTime CompletedDate { get; set; }   // Дата выполнения
        public string Responsible { get; set; }       // Кто выполнил
        public string WorkPerformed { get; set; }     // Что сделано
        public decimal Cost { get; set; }             // Стоимость
        public string Notes { get; set; }             // Примечания
    }
}
