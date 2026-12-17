using System.Collections.Generic;

List<string> tasks = new List<string> { "Код", "Тест", "Код" };
tasks.Add("Отчёт");
InsertTaskSafe(tasks, 1, "План");
PrintTasks(tasks);

tasks.Remove("Код");
RemoveTaskAtSafe(tasks, 1);
Console.WriteLine("После удалений:");
PrintTasks(tasks);

int index = tasks.IndexOf("Код");
Console.WriteLine(index >= 0 ? $"Первый индекс: {index}" : "Задача не найдена");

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
