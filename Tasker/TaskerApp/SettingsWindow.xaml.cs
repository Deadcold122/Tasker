using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using TaskerApp.Services;

namespace TaskerApp
{
    public partial class SettingsWindow : Window
    {
        private readonly SettingsService _settingsService;
        private readonly NotificationService _notificationService;
        private bool _darkTheme;

        public SettingsWindow(SettingsService settingsService, NotificationService notificationService)
        {
            InitializeComponent();
            _settingsService = settingsService;
            _notificationService = notificationService;

            var settings = _settingsService.Load();
            _darkTheme = settings.DarkTheme;
            DarkThemeToggle.IsChecked = _darkTheme;
            NotificationsToggle.IsChecked = settings.NotificationsEnabled;

            var intervalIndex = settings.NotificationIntervalMinutes switch
            {
                5 => 0,
                10 => 1,
                15 => 2,
                30 => 3,
                60 => 4,
                _ => 0
            };
            IntervalComboBox.SelectedIndex = intervalIndex;
        }

        private void DarkThemeToggle_Changed(object sender, RoutedEventArgs e)
        {
            _darkTheme = DarkThemeToggle.IsChecked == true;
            ThemeDescription.Text = _darkTheme ? "Тёмная тема" : "Светлая тема";
        }

        private void NotificationsToggle_Changed(object sender, RoutedEventArgs e)
        {
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            var settings = _settingsService.Load();
            settings.DarkTheme = _darkTheme;
            settings.NotificationsEnabled = NotificationsToggle.IsChecked == true;

            var interval = IntervalComboBox.SelectedIndex switch
            {
                0 => 5,
                1 => 10,
                2 => 15,
                3 => 30,
                4 => 60,
                _ => 5
            };
            settings.NotificationIntervalMinutes = interval;

            _settingsService.Save(settings);
            _notificationService.Enabled = settings.NotificationsEnabled;
            _notificationService.IntervalMinutes = settings.NotificationIntervalMinutes;

            DialogResult = true;
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }

        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
                DragMove();
        }
    }
}
