using System;
using System.Collections.Generic;
using System.Text;

namespace MaintenanceApp.Data.Models
{
    public class Equipment
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Manufacturer { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string SerialNumber { get; set; } = string.Empty;
        public string InventoryNumber { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime NextMaintenanceDate { get; set; }
        public bool IsSelected { get; set; }
    }

}
