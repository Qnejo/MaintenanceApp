using System;
using System.Collections.Generic;
using System.Text;

namespace MaintenanceApp.Data.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }          // Логин
        public string Email { get; set; }             // Email
        public string FullName { get; set; }          // ФИО
        public string Role { get; set; }              // Админ, Инженер, Мастер
        public string Department { get; set; }        // Отдел/цех
        public string Phone { get; set; }             // Телефон
        public bool IsActive { get; set; }            // Активен
        public DateTime CreatedAt { get; set; }       // Дата создания
    }
}
