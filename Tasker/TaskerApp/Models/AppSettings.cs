using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace TaskerApp.Models
{
    public class AppSettings : INotifyPropertyChanged
    {
        private bool _darkTheme = true;
        public bool DarkTheme
        {
            get => _darkTheme;
            set { _darkTheme = value; OnPropertyChanged(); }
        }

        private bool _notificationsEnabled = true;
        public bool NotificationsEnabled
        {
            get => _notificationsEnabled;
            set { _notificationsEnabled = value; OnPropertyChanged(); }
        }

        private int _notificationIntervalMinutes = 5;
        public int NotificationIntervalMinutes
        {
            get => _notificationIntervalMinutes;
            set { _notificationIntervalMinutes = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
