using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;

namespace MauiTodolist
{
    // модель задачи
    public class TodoItem : INotifyPropertyChanged
    {
        private string _title;
        private bool _isDone;

        public string Title
        {
            get { return _title; }
            set
            {
                _title = value;
                OnPropertyChanged("Title");
            }
        }

        public bool IsDone
        {
            get { return _isDone; }
            set
            {
                _isDone = value;
                OnPropertyChanged("IsDone");
            }
        }

        // Команда удаления для конкретной строки
        public ICommand DeleteCommand { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string name)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(name));
            }
        }
    }

   //Логика списка
    public class TodoViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<TodoItem> Items { get; set; }

        private string _newTitle;
        public string NewTitle
        {
            get { return _newTitle; }
            set
            {
                _newTitle = value;
                OnPropertyChanged("NewTitle");
            }
        }

        public ICommand AddCommand { get; set; }

        public TodoViewModel()
        {
            Items = new ObservableCollection<TodoItem>();
            AddCommand = new Command(AddTodo);
        }

        private void AddTodo()
        {
            if (string.IsNullOrWhiteSpace(NewTitle)) return;

            TodoItem item = new TodoItem();
            item.Title = NewTitle.Trim();
            item.IsDone = false;
            item.DeleteCommand = new Command(() => Items.Remove(item));

            Items.Add(item);
            NewTitle = "";
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string name)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(name));
            }
        }
    }
}