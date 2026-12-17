using System.Collections.Generic;

Console.Write("Сколько задач добавить сначала: ");
int count = Convert.ToInt32(Console.ReadLine());

List<string> tasks = new List<string>();

for (int i = 0; i < count; i++)
{
    Console.Write($"Задача {i + 1}: ");
    string title = Console.ReadLine() ?? "";
    tasks.Add(title);
}

Console.WriteLine("\nИсходный список:");
PrintTasks(tasks);

Console.Write("\nНовая задача для добавления в конец: ");
string newTask = Console.ReadLine() ?? "";
tasks.Add(newTask);
Console.WriteLine("Задача добавлена");

Console.Write("\nЗадача для вставки: ");
string insertTitle = Console.ReadLine() ?? "";
Console.Write("Индекс вставки: ");
int insertIndex = Convert.ToInt32(Console.ReadLine());

Console.WriteLine(InsertTaskSafe(tasks, insertIndex, insertTitle)
    ? "Задача вставлена"
    : "Недопустимый индекс вставки");

Console.Write("\nНазвание задачи для удаления: ");
string removeTitle = Console.ReadLine() ?? "";

Console.WriteLine(tasks.Remove(removeTitle)
    ? "Первое совпадение удалено"
    : "Задача не найдена");

Console.Write("\nИндекс задачи для удаления: ");
int removeIndex = Convert.ToInt32(Console.ReadLine());

Console.WriteLine(RemoveTaskAtSafe(tasks, removeIndex)
    ? "Задача по индексу удалена"
    : "Недопустимый индекс удаления");

Console.Write("\nНазвание задачи для поиска: ");
string searchTitle = Console.ReadLine() ?? "";
int foundIndex = tasks.IndexOf(searchTitle);

if (foundIndex == -1)
{
    Console.WriteLine("Задача не найдена");
}
else
{
    Console.WriteLine($"Первый индекс: {foundIndex}");
}

Console.WriteLine("\n>>> Итоговый список дел <<<\n");
Console.WriteLine($"Количество задач: {tasks.Count}");
PrintTasks(tasks);

Console.Write("\nВведите название задачи для подсчёта совпадений: ");
string countTitle = Console.ReadLine() ?? "";
Console.WriteLine($"Количество совпадений: {CountTask(tasks, countTitle)}");

bool InsertTaskSafe(List<string> tasks, int index, string title)
{
    if (index < 0 || index > tasks.Count)
    {
        return false;
    }

    tasks.Insert(index, title);
    return true;
}

void PrintTasks(List<string> tasks)
{
    if (tasks.Count == 0)
    {
        Console.WriteLine("Список пуст");
        return;
    }

    for (int i = 0; i < tasks.Count; i++)
    {
        Console.WriteLine($"{i}: {tasks[i]}");
    }
}

bool RemoveTaskAtSafe(List<string> tasks, int index)
{
    if (index < 0 || index >= tasks.Count)
    {
        return false;
    }

    tasks.RemoveAt(index);
    return true;
}

int CountTask(List<string> tasks, string title)
{
    int matches = 0;

    foreach (string item in tasks)
    {
        if (item == title)
        {
            matches++;
        }
    }

    return matches;
}
