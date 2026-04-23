using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Microsoft.Win32;
using TaskerApp.Models;
using TaskerApp.Services;
using TaskStatus = TaskerApp.Models.TaskStatus;
using TaskPriority = TaskerApp.Models.TaskPriority;

namespace TaskerApp
{
    public partial class MainWindow : Window
    {
        private readonly TaskService _taskService;
        private readonly SettingsService _settingsService;
        private readonly NotificationService _notificationService;
        private readonly DispatcherTimer _deadlineTimer;
        private ObservableCollection<TaskFile> _attachedFiles = new();

        public MainWindow()
        {
            InitializeComponent();

            _taskService = new TaskService();
            _settingsService = new SettingsService();
            _notificationService = new NotificationService();

            LoadSettings();
            LoadTasks();

            _deadlineTimer = new DispatcherTimer { Interval = TimeSpan.FromMinutes(1) };
            _deadlineTimer.Tick += DeadlineTimer_Tick;
            _deadlineTimer.Start();

            CheckDeadlines();
        }

        private void LoadSettings()
        {
            var settings = _settingsService.Load();
            _notificationService.Enabled = settings.NotificationsEnabled;
            _notificationService.IntervalMinutes = settings.NotificationIntervalMinutes;
        }

        private void LoadTasks()
        {
            var tasks = _taskService.LoadTasks();
            foreach (var task in tasks)
            {
                AddTaskToUI(task);
            }
            UpdateTaskCount();
        }

        private void CreateTask_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleBox.Text))
            {
                ShowNotification("Введите название задачи");
                return;
            }

            var priority = PriorityBox.SelectedIndex switch
            {
                0 => TaskPriority.Low,
                1 => TaskPriority.Medium,
                2 => TaskPriority.High,
                3 => TaskPriority.Critical,
                _ => TaskPriority.Medium
            };

            var deadline = DeadlinePicker.SelectedDate ?? DateTime.Now.AddDays(7);

            var task = new TaskItem
            {
                Title = TitleBox.Text.Trim(),
                Description = DescriptionBox.Text.Trim(),
                Deadline = deadline,
                Priority = priority,
                Status = TaskStatus.Active,
                CreatedAt = DateTime.Now
            };

            foreach (var file in _attachedFiles)
            {
                task.Files.Add(new TaskFile { FileName = file.FileName, FilePath = file.FilePath });
            }

            _taskService.SaveTask(task);
            AddTaskToUI(task);
            UpdateTaskCount();

            TitleBox.Clear();
            DescriptionBox.Clear();
            DeadlinePicker.SelectedDate = null;
            PriorityBox.SelectedIndex = 1;
            _attachedFiles.Clear();
            FilesList.ItemsSource = null;

            ShowNotification("Задача создана!");
        }

        private void AddTaskToUI(TaskItem task)
        {
            if (EmptyStateText != null)
                EmptyStateText.Visibility = Visibility.Collapsed;

            var card = new Border
            {
                Style = (Style)FindResource("TaskCard"),
                Margin = new Thickness(0, 0, 0, 12)
            };

            var grid = new Grid();
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            // Header
            var headerStack = new StackPanel { Orientation = Orientation.Horizontal };

            var priorityDot = new System.Windows.Shapes.Ellipse
            {
                Width = 12, Height = 12,
                Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString(task.PriorityColor)),
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 10, 0)
            };
            headerStack.Children.Add(priorityDot);

            var titleText = new TextBlock
            {
                Text = task.Title,
                FontSize = 17,
                FontWeight = FontWeights.SemiBold,
                Foreground = Brushes.White,
                VerticalAlignment = VerticalAlignment.Center
            };
            headerStack.Children.Add(titleText);

            var statusColor = task.Status == TaskStatus.Completed
                ? Color.FromRgb(76, 175, 80)
                : task.Status == TaskStatus.Overdue
                    ? Color.FromRgb(244, 67, 54)
                    : Color.FromRgb(255, 152, 0);

            var statusText = new TextBlock
            {
                Text = task.DisplayStatus,
                FontSize = 11,
                Foreground = new SolidColorBrush(statusColor),
                Margin = new Thickness(12, 0, 0, 0),
                VerticalAlignment = VerticalAlignment.Center
            };
            headerStack.Children.Add(statusText);

            Grid.SetRow(headerStack, 0);
            grid.Children.Add(headerStack);

            // Description
            if (!string.IsNullOrWhiteSpace(task.Description))
            {
                var descText = new TextBlock
                {
                    Text = task.Description,
                    FontSize = 13,
                    Foreground = new SolidColorBrush(Color.FromRgb(160, 160, 180)),
                    Margin = new Thickness(0, 8, 0, 0),
                    TextWrapping = TextWrapping.Wrap
                };
                Grid.SetRow(descText, 1);
                grid.Children.Add(descText);
            }

            // Meta
            var metaStack = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 12, 0, 0) };

            var deadlineText = new TextBlock
            {
                Text = $"⏰ {task.Deadline:dd.MM.yyyy}",
                FontSize = 12,
                Foreground = new SolidColorBrush(Color.FromRgb(136, 136, 160)),
                Margin = new Thickness(0, 0, 16, 0)
            };
            metaStack.Children.Add(deadlineText);

            var timeRemaining = new TextBlock
            {
                Text = task.TimeRemaining,
                FontSize = 12,
                Foreground = DateTime.Now > task.Deadline && task.Status != TaskStatus.Completed
                    ? new SolidColorBrush(Color.FromRgb(244, 67, 54))
                    : new SolidColorBrush(Color.FromRgb(136, 136, 160))
            };
            metaStack.Children.Add(timeRemaining);

            Grid.SetRow(metaStack, 2);
            grid.Children.Add(metaStack);

            // Actions
            var actionsStack = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 12, 0, 0) };

            if (task.Files.Count > 0)
            {
                var filesText = new TextBlock
                {
                    Text = $"📎 {task.Files.Count} файл(ов)",
                    FontSize = 12,
                    Foreground = new SolidColorBrush(Color.FromRgb(136, 136, 160)),
                    Margin = new Thickness(0, 0, 16, 0),
                    VerticalAlignment = VerticalAlignment.Center
                };
                actionsStack.Children.Add(filesText);
            }

            var completeBtn = new Button
            {
                Content = task.Status == TaskStatus.Completed ? "↩ Вернуть" : "✓ Завершить",
                Style = (Style)FindResource("SecondaryButton"),
                Margin = new Thickness(0, 0, 8, 0),
                FontSize = 12,
                Padding = new Thickness(12, 6, 12, 6)
            };
            completeBtn.Click += (s, e) => ToggleTaskComplete(task, card);
            actionsStack.Children.Add(completeBtn);

            var deleteBtn = new Button
            {
                Content = "🗑 Удалить",
                Style = (Style)FindResource("DeleteButton"),
                FontSize = 12,
                Padding = new Thickness(12, 6, 12, 6)
            };
            deleteBtn.Click += (s, e) => DeleteTask(task, card);
            actionsStack.Children.Add(deleteBtn);

            Grid.SetRow(actionsStack, 3);
            grid.Children.Add(actionsStack);

            card.Child = grid;
            TaskListPanel.Children.Add(card);
        }

        private void ToggleTaskComplete(TaskItem task, Border card)
        {
            task.Status = task.Status == TaskStatus.Completed ? TaskStatus.Active : TaskStatus.Completed;
            _taskService.SaveTask(task);
            TaskListPanel.Children.Remove(card);
            AddTaskToUI(task);
            UpdateTaskCount();
        }

        private void DeleteTask(TaskItem task, Border card)
        {
            var result = MessageBox.Show("Удалить задачу?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                _taskService.DeleteTask(task.Id);
                TaskListPanel.Children.Remove(card);
                UpdateTaskCount();
                if (TaskListPanel.Children.Count <= 1)
                    EmptyStateText.Visibility = Visibility.Visible;
            }
        }

        private void UpdateTaskCount()
        {
            var count = TaskListPanel.Children.OfType<Border>().Count();
            TaskCountText.Text = $"{count} задач";
        }

        private void AddFileButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog { Multiselect = true, Filter = "Все файлы|*.*" };
            if (dialog.ShowDialog() == true)
            {
                foreach (var file in dialog.FileNames)
                {
                    _attachedFiles.Add(new TaskFile { FileName = Path.GetFileName(file), FilePath = file });
                }
                FilesList.ItemsSource = _attachedFiles;
            }
        }

        private void DeadlineTimer_Tick(object? sender, EventArgs e) => CheckDeadlines();

        private void CheckDeadlines()
        {
            if (!_notificationService.Enabled) return;
            var tasks = _taskService.LoadTasks();
            foreach (var t in tasks.Where(t => t.Status != TaskStatus.Completed && !t.DeadlineNotificationSent))
            {
                if (DateTime.Now > t.Deadline)
                {
                    t.DeadlineNotificationSent = true;
                    _taskService.SaveTask(t);
                    _notificationService.Show($"Дедлайн задачи \"{t.Title}\" истёк!");
                }
                else if ((t.Deadline - DateTime.Now).TotalMinutes <= _notificationService.IntervalMinutes)
                {
                    _notificationService.Show($"Скоро дедлайн: \"{t.Title}\"");
                }
            }
        }

        private void Settings_Click(object sender, RoutedEventArgs e)
        {
            var settingsWindow = new SettingsWindow(_settingsService, _notificationService) { Owner = this };
            if (settingsWindow.ShowDialog() == true)
            {
                LoadSettings();
            }
        }

        private void ShowNotification(string message) => Debug.WriteLine(message);

        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left) DragMove();
        }

        private void Minimize_Click(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;
        private void Close_Click(object sender, RoutedEventArgs e) => Close();
    }
}
