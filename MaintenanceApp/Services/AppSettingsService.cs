namespace MaintenanceApp.Services
{
    public class AppSettingsService
    {
        public bool isUserListCardMode
        {
            get => Preferences.Default.Get(nameof(isUserListCardMode), true);
            set => Preferences.Default.Set(nameof(isUserListCardMode), value);
        }
    }
}