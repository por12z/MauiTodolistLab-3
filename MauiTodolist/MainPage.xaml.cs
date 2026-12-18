namespace MauiTodolist
{
    public partial class MainPage : ContentPage
    {
        private TodoViewModel _viewModel;

        public MainPage()
        {
            InitializeComponent();

            _viewModel = new TodoViewModel();
            TasksList.ItemsSource = _viewModel.Items;
        }

        private void OnAddClicked(object sender, EventArgs e)
        {
            _viewModel.Add(TitleEntry.Text);
            TitleEntry.Text = string.Empty;
            TasksList.ItemsSource = null;
            TasksList.ItemsSource = _viewModel.Items;
        }

        private void OnCheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            CheckBox box = (CheckBox)sender;
            TodoItem item = (TodoItem)box.BindingContext;
            item.IsDone = e.Value;
        }

        private void OnDeleteClicked(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            TodoItem item = (TodoItem)btn.BindingContext;

            _viewModel.Remove(item);
            TasksList.ItemsSource = null;
            TasksList.ItemsSource = _viewModel.Items;
        }
    }
}