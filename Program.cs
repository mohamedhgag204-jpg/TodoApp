using System.Text.Json;
using TodoApp;

string filePath = "tasks.json";
List<TaskItem> tasks = LoadTasks(filePath);

while (true)
{
    Console.WriteLine("\n1. Add Task | 2. View Tasks | 3. Complete Task | 4. Exit");
    Console.Write("Choose an option: ");
    string? choice = Console.ReadLine();

    if (choice == "1")
    {
        Console.Write("Enter task title: ");
        string title = Console.ReadLine() ?? "";
        int newId = tasks.Count > 0 ? tasks.Max(t => t.Id) + 1 : 1;
        tasks.Add(new TaskItem { Id = newId, Title = title, IsCompleted = false });
        SaveTasks(filePath, tasks);
    }
    else if (choice == "2")
    {
        foreach (var t in tasks)
            Console.WriteLine($"[{t.Id}] {(t.IsCompleted ? "[X]" : "[ ]")} {t.Title}");
    }
    else if (choice == "3")
    {
        Console.Write("Enter task ID to complete: ");
        if (int.TryParse(Console.ReadLine(), out int id))
        {
            var task = tasks.FirstOrDefault(t => t.Id == id);
            if (task != null)
            {
                task.IsCompleted = true;
                SaveTasks(filePath, tasks);
            }
        }
    }
    else if (choice == "4") break;
}

static void SaveTasks(string path, List<TaskItem> tasks)
{
    try
    {
        string json = JsonSerializer.Serialize(tasks, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(path, json);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error saving tasks: {ex.Message}");
    }
}

static List<TaskItem> LoadTasks(string path)
{
    try
    {
        if (!File.Exists(path)) return new List<TaskItem>();
        string json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<List<TaskItem>>(json) ?? new List<TaskItem>();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error loading tasks: {ex.Message}");
        return new List<TaskItem>();
    }
}