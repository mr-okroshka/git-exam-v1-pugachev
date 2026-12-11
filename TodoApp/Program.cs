using System.Threading.Tasks;

public class Programm
{
    private static readonly List<Task> tasks = new List<Task>();
    private static int nextId = 1;
    public static void Main(string[] args)
    {
        Console.WriteLine("Крутой список задач!");
    }

    public static void AddTask(string title, TaskPriority priority = TaskPriority.Medium)
    {
        tasks.Add(new Task(nextId++, title,priority));
    }
    public static void MarkDone(int id)
    {
        var task = tasks.FirstOrDefault(t => t.Id == id) ?? throw new ArgumentException($"Задача с id={id} не найдена.", nameof(id));
        task.Done = true;
    }
}
public enum TaskPriority
{
    High,
    Medium,
    Low
}
public class Task
{
    public Task(int id, string title, TaskPriority priority)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be empty!");
        Id = id;
        Title = title;
        Done = false;
        Priority = priority;
    }
    public TaskPriority Priority { get; set; }
    public int Id {  get; private set; }
    public string Title { get; private set; } 
    public bool Done { get; set; }

}