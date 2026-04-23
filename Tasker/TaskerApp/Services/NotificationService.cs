using System.Windows;

namespace TaskerApp.Services
{
    public class NotificationService
    {
        public bool Enabled { get; set; } = true;
        public int IntervalMinutes { get; set; } = 5;

        public void Show(string message)
        {
            if (!Enabled) return;

            Application.Current.Dispatcher.Invoke(() =>
            {
                var toast = new ToastWindow(message);
                toast.Show();
            });
        }
    }
}
