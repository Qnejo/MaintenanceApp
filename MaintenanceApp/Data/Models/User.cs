using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MaintenanceApp.Data.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Логин обязателен")]
        [Display(Name = "Логин")]
        public string Username { get; set; }          // Логин

        [Required(ErrorMessage = "Пароль обязателен")]
        [Display(Name = "Пароль")]
        public string Password { get; set; }     // Хэш пароля

        [Required(ErrorMessage = "Электронная почта обязательна")]
        [Display(Name = "Электронная почта")]
        public string Email { get; set; }             // Email

        [Required(ErrorMessage = "Телефон обязателен")]
        [Display(Name = "Телефон")]
        public string Phone { get; set; }             // Телефон

        [Required(ErrorMessage = "ФИО обязательно")]
        [Display(Name = "ФИО")]
        public string FullName { get; set; }          // ФИО

        [Required(ErrorMessage = "Роль обязательна")]
        [Display(Name = "Роль")]
        public string Role { get; set; }              // Админ, Инженер, Мастер

        [Required(ErrorMessage = "Отдел/Цех обязателен")]
        [Display(Name = "Отдел/Цех")]
        public string Department { get; set; }        // Отдел/цех

        [Display(Name = "Дата создания")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;   // Дата создания

        [Display(Name = "Дата последнего входа")]
        public DateTime? LastLogin { get; set; }     // Дата последнего входа

        [Display(Name = "Дата блокировки")]
        public DateTime? BlockedAt { get; set; }     // Дата блокировки (null, если не заблокирован)

        public bool IsActive { get; set; } = true;           // Активен

        [NotMapped]
        public string DisplayName => $"{FullName} ({Role})"; // Для отображения в списках
    }
}
