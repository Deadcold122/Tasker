using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace TaskerApp.Models
{
    public enum TaskPriority { Low, Medium, High, Critical }
    public enum TaskStatus { Active, Completed, Overdue }

    public class TaskFile : INotifyPropertyChanged
    {
        private string _fileName = string.Empty;
        public string FileName
        {
            get => _fileName;
            set { _fileName = value; OnPropertyChanged(); }
        }

        private string _filePath = string.Empty;
        public string FilePath
        {
            get => _filePath;
            set { _filePath = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public class TaskItem : INotifyPropertyChanged
    {
        private Guid _id = Guid.NewGuid();
        public Guid Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(); }
        }

        private string _title = string.Empty;
        public string Title
        {
            get => _title;
            set { _title = value; OnPropertyChanged(); OnPropertyChanged(nameof(DisplayStatus)); }
        }

        private string _description = string.Empty;
        public string Description
        {
            get => _description;
            set { _description = value; OnPropertyChanged(); }
        }

        private DateTime _deadline;
        public DateTime Deadline
        {
            get => _deadline;
            set { _deadline = value; OnPropertyChanged(); OnPropertyChanged(nameof(TimeRemaining)); OnPropertyChanged(nameof(DisplayStatus)); }
        }

        private TaskPriority _priority = TaskPriority.Medium;
        public TaskPriority Priority
        {
            get => _priority;
            set { _priority = value; OnPropertyChanged(); OnPropertyChanged(nameof(PriorityColor)); }
        }

        private TaskStatus _status = TaskStatus.Active;
        public TaskStatus Status
        {
            get => _status;
            set { _status = value; OnPropertyChanged(); OnPropertyChanged(nameof(DisplayStatus)); }
        }

        private ObservableCollection<TaskFile> _files = new();
        public ObservableCollection<TaskFile> Files
        {
            get => _files;
            set { _files = value; OnPropertyChanged(); }
        }

        private DateTime _createdAt = DateTime.Now;
        public DateTime CreatedAt
        {
            get => _createdAt;
            set { _createdAt = value; OnPropertyChanged(); }
        }

        private bool _deadlineNotificationSent = false;
        public bool DeadlineNotificationSent
        {
            get => _deadlineNotificationSent;
            set { _deadlineNotificationSent = value; OnPropertyChanged(); }
        }

        public string TimeRemaining
        {
            get
            {
                if (Status == TaskStatus.Completed) return "Завершено";
                var diff = Deadline - DateTime.Now;
                if (diff.TotalDays < 0) return $"Просрочено на {Math.Abs(diff.TotalDays):0} дн.";
                if (diff.TotalDays < 1) return $"{diff.TotalHours:0} ч. осталось";
                if (diff.TotalDays < 7) return $"{diff.TotalDays:0} дн. осталось";
                return $"{diff.TotalDays / 7:0} нед. осталось";
            }
        }

        public string DisplayStatus
        {
            get
            {
                if (Status == TaskStatus.Completed) return "✓ Завершено";
                if (DateTime.Now > Deadline) return "⚠ Просрочено";
                return "● Активно";
            }
        }

        public string PriorityColor => Priority switch
        {
            TaskPriority.Low => "#4CAF50",
            TaskPriority.Medium => "#FF9800",
            TaskPriority.High => "#F44336",
            TaskPriority.Critical => "#9C27B0",
            _ => "#888888"
        };

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
