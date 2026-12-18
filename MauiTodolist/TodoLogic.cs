using System.Collections.Generic;

namespace MauiTodolist
{
    // Данные в одной задачи
    public class TodoItem
    {
        public string Title { get; set; }
        public bool IsDone { get; set; }
    }

    // логика списка
    public class TodoViewModel
    {
        public List<TodoItem> Items { get; set; }

        public TodoViewModel()
        {
            // Список создаётся пустым
            Items = new List<TodoItem>();
        }

        public void Add(string title)
        {
            if (string.IsNullOrWhiteSpace(title)) return;

            TodoItem item = new TodoItem();
            item.Title = title.Trim();
            item.IsDone = false;
            Items.Add(item);
        }

        public void Remove(TodoItem item)
        {
            if (item != null)
            {
                Items.Remove(item);
            }
        }

        public void Toggle(TodoItem item)
        {
            if (item != null)
            {
                item.IsDone = !item.IsDone;
            }
        }
    }
}