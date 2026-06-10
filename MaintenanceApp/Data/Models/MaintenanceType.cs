using System;
using System.Collections.Generic;
using System.Text;

namespace MaintenanceApp.Data.Models
{
    public class MaintenanceType
    {
        public int Id { get; set; }
        public string Name { get; set; }              // Ежемесячное, Квартальное...
        public int IntervalDays { get; set; }         // Интервал в днях
        public string Description { get; set; }       // Описание
    }
}
