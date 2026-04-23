using System;
using System.Windows;
using System.Windows.Threading;

namespace TaskerApp
{
    public partial class ToastWindow : Window
    {
        private readonly DispatcherTimer _autoCloseTimer;

        public ToastWindow(string message)
        {
            InitializeComponent();
            MessageText.Text = message;

            _autoCloseTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(5)
            };
            _autoCloseTimer.Tick += (s, e) => Close();
        }

        private void ToastWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // Position in bottom-right corner
            var workArea = SystemParameters.WorkArea;
            Left = workArea.Right - ActualWidth - 20;
            Top = workArea.Bottom - ActualHeight - 20;

            _autoCloseTimer.Start();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
