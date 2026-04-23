using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using TaskerApp.Models;

namespace TaskerApp.Services
{
    public class TaskService
    {
        private readonly string _tasksDirectory;
        private readonly string _tasksFile;

        public TaskService()
        {
            _tasksDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "TaskerApp");
            _tasksFile = Path.Combine(_tasksDirectory, "tasks.json");

            if (!Directory.Exists(_tasksDirectory))
                Directory.CreateDirectory(_tasksDirectory);
        }

        public List<TaskItem> LoadTasks()
        {
            if (!File.Exists(_tasksFile))
                return new List<TaskItem>();

            try
            {
                var json = File.ReadAllText(_tasksFile);
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    WriteIndented = true
                };
                var tasks = JsonSerializer.Deserialize<List<TaskItem>>(json, options);
                return tasks ?? new List<TaskItem>();
            }
            catch
            {
                return new List<TaskItem>();
            }
        }

        public void SaveTask(TaskItem task)
        {
            var tasks = LoadTasks();
            
            // Update or add
            var existing = tasks.Find(t => t.Id == task.Id);
            if (existing != null)
            {
                tasks.Remove(existing);
            }
            tasks.Add(task);

            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNameCaseInsensitive = true
            };
            var json = JsonSerializer.Serialize(tasks, options);
            File.WriteAllText(_tasksFile, json);
        }

        public void DeleteTask(Guid taskId)
        {
            var tasks = LoadTasks();
            tasks.RemoveAll(t => t.Id == taskId);

            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };
            var json = JsonSerializer.Serialize(tasks, options);
            File.WriteAllText(_tasksFile, json);
        }

        public void SaveAllTasks(List<TaskItem> tasks)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };
            var json = JsonSerializer.Serialize(tasks, options);
            File.WriteAllText(_tasksFile, json);
        }
    }
}
