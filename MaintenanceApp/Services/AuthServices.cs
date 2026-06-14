namespace MaintenanceApp.Services
{
    public class AuthService
    {
        private readonly DataService _dataService;

        public AuthService(DataService dataService)
        {
            _dataService = dataService;
        }

        // Проверка входа
        public async Task<bool> Login(string username, string password)
        {
            var user = await _dataService.GetUserByUsernameAsync(username);

            if (user != null && user.Password == password && user.IsActive)
            {
                // Сохраняем данные в Preferences (как сессия в Flask)
                Preferences.Default.Set("user_id", user.Id);
                Preferences.Default.Set("user_name", user.FullName);
                Preferences.Default.Set("user_role", user.Role);
                Preferences.Default.Set("is_logged_in", true);
                return true;
            }
            return false;
        }

        // Выход (как session.clear())
        public void Logout()
        {
            Preferences.Default.Remove("user_id");
            Preferences.Default.Remove("user_name");
            Preferences.Default.Remove("user_role");
            Preferences.Default.Remove("is_logged_in");
        }

        // Проверка авторизации
        public bool IsLoggedIn => Preferences.Default.Get("is_logged_in", false);

        // Получить роль
        public string UserRole => Preferences.Default.Get("user_role", "Guest");

        // Получить имя
        public string UserName => Preferences.Default.Get("user_name", "Гость");

        // Получить ID
        public int UserId => Preferences.Default.Get("user_id", 0);

        // Проверка роли
        public bool HasRole(string role) => UserRole == role;

        public bool HasAnyRole(params string[] roles) => roles.Contains(UserRole);

        public bool CheckIsMe(int Id) => UserId == Id;
    }
}