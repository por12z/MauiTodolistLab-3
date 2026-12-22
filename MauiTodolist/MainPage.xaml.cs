namespace MauiTodolist
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            BindingContext = new TodoViewModel();
        }
    }
}