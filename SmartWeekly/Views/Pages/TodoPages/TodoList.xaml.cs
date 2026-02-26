using Microsoft.Extensions.DependencyInjection;
using SmartWeekly.ViewModels.Pages.TodoPages;
using System.Windows.Controls;

namespace SmartWeekly.Views.Pages.TodoPages
{
    /// <summary>
    /// TodoList.xaml 的交互逻辑
    /// </summary>
    public partial class TodoList : UserControl
    {
        public TodoList()
        {
            InitializeComponent(); 
            DataContext = App.Current.Services.GetService<TodoListViewModel>();
        }
    }
}
