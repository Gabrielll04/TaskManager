using System.Text.Json;
using TaskManager.Models;

namespace TaskManager.Services
{
    internal class TaskServices
    {
        private string _filePath = "tasks.json";
        private List<TaskItem> _tasks = [];
        private int _nextId = 1;
        private static readonly JsonSerializerOptions s_writeOptions = new(){ WriteIndented = true };

        public TaskServices()
        {
            LoadFromFile();

        }

        public void AddTask(string title, string? description = null)
        {
            TaskItem task = new() { Id = _nextId, Title = title, Description = description };
            _tasks.Add(task);
            SaveToFile();
        }

        public List<TaskItem> GetAll() => _tasks;

        public void UpdateTask(int id, string newTitle, string? newDescription = null)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            if (task != null)
            {
                task.Title = newTitle;
                task.Description = newDescription;
                SaveToFile();
            }
        }

        public void DeleteTask(int id)
        {
            _tasks.RemoveAll(t => t.Id == id);
            SaveToFile();
        }

        public void ToggleCompletion(int id)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            if (task != null) 
            {
                task.IsCompleted = !task.IsCompleted;
                SaveToFile();
            }
        }

        private void SaveToFile() 
        {
            var json = JsonSerializer.Serialize(_tasks, s_writeOptions);
            File.WriteAllText(_filePath, json);
        }

        private void LoadFromFile()
        {
            if (!File.Exists(_filePath))
                return;


            var json = File.ReadAllText(_filePath);
            _tasks = JsonSerializer.Deserialize<List<TaskItem>>(json) ?? [];

            if (_tasks.Count != 0) 
            {
                _nextId = _tasks.Max(t => t.Id) + 1;
            }
        }
    }
}
