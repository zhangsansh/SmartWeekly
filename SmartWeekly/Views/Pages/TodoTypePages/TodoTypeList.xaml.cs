using Microsoft.Extensions.DependencyInjection;
using SmartWeekly.ViewModels.Pages.TodoTypePages;
using System.Windows.Controls;

namespace SmartWeekly.Views.Pages.TodoTypePages
{
    /// <summary>
    /// TodoTypeList.xaml 的交互逻辑
    /// </summary>
    public partial class TodoTypeList : UserControl
    {
        public TodoTypeList()
        {
            InitializeComponent();
            DataContext = App.Current.Services.GetService<TodoTypeListViewModel>();
        }
    }
}
