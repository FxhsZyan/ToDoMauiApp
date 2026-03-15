using System.Collections.ObjectModel;
using System.Text.Json;
using TodoMauiApp.Models;

namespace TodoMauiApp.Services
{
    public class TodoDataService
    {
        private static TodoDataService? _instance;
        public static TodoDataService Instance => _instance ??= new TodoDataService();

        public ObservableCollection<ToDoClass> TodoItems { get; set; }
        public ObservableCollection<ToDoClass> CompletedItems { get; set; }

        private int _nextId = 1;
        private const string TodosKeyPrefix = "UserTodos_";
        private const string CompletedKeyPrefix = "UserCompleted_";

        private TodoDataService()
        {
            TodoItems = new ObservableCollection<ToDoClass>();
            CompletedItems = new ObservableCollection<ToDoClass>();
        }

        public async Task LoadUserTodos(int userId)
        {
            TodoItems.Clear();
            CompletedItems.Clear();

            var todosJson = Preferences.Get($"{TodosKeyPrefix}{userId}", null);
            if (!string.IsNullOrEmpty(todosJson))
            {
                try
                {
                    var todos = JsonSerializer.Deserialize<List<ToDoClass>>(todosJson);
                    if (todos != null)
                    {
                        foreach (var todo in todos)
                        {
                            TodoItems.Add(todo);
                        }
                    }
                }
                catch { }
            }

            var completedJson = Preferences.Get($"{CompletedKeyPrefix}{userId}", null);
            if (!string.IsNullOrEmpty(completedJson))
            {
                try
                {
                    var completed = JsonSerializer.Deserialize<List<ToDoClass>>(completedJson);
                    if (completed != null)
                    {
                        foreach (var item in completed)
                        {
                            CompletedItems.Add(item);
                        }
                    }
                }
                catch { }
            }

            var allItems = TodoItems.Concat(CompletedItems);
            _nextId = allItems.Any() ? allItems.Max(t => t.item_id) + 1 : 1;
        }

        public async Task SaveUserTodos(int userId)
        {
            try
            {
                var todosJson = JsonSerializer.Serialize(TodoItems.ToList());
                Preferences.Set($"{TodosKeyPrefix}{userId}", todosJson);

                var completedJson = JsonSerializer.Serialize(CompletedItems.ToList());
                Preferences.Set($"{CompletedKeyPrefix}{userId}", completedJson);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error saving todos: {ex.Message}");
            }
        }

        public void AddTodo(ToDoClass todo)
        {
            todo.item_id = _nextId++;
            todo.user_id = AuthService.Instance.GetUserId();
            TodoItems.Add(todo);
            _ = SaveUserTodos(todo.user_id);
        }

        public void UpdateTodo(ToDoClass todo)
        {
            _ = SaveUserTodos(todo.user_id);
        }

        public void DeleteTodo(ToDoClass todo)
        {
            TodoItems.Remove(todo);
            CompletedItems.Remove(todo);
            _ = SaveUserTodos(todo.user_id);
        }

        public void CompleteTodo(ToDoClass todo)
        {
            todo.status = "completed";
            TodoItems.Remove(todo);
            CompletedItems.Add(todo);
            _ = SaveUserTodos(todo.user_id);
        }

        public void IncompleteTodo(ToDoClass todo)
        {
            todo.status = "pending";
            CompletedItems.Remove(todo);
            TodoItems.Add(todo);
            _ = SaveUserTodos(todo.user_id);
        }

        public void ClearTodos()
        {
            TodoItems.Clear();
            CompletedItems.Clear();
        }

        public int GetNextId()
        {
            return _nextId++;
        }
    }
}