using System;
using System.Collections.Generic;
using System.Text;

namespace MaintenanceApp.Data.Models
{
    public class Location
    {
        public int Id { get; set; }
        public string Name { get; set; }              // Цех 1, Цех 2, Склад...
        public string Description { get; set; }
    }
}
