using SmartWeekly.DBContext;
using SmartWeekly.ViewModels.Pages.TodoPages;
using System.Windows;

namespace SmartWeekly.Views.Pages.TodoPages
{
    /// <summary>
    /// TodoAddEdit.xaml 的交互逻辑
    /// </summary>
    public partial class TodoAddEdit : Window
    {
        public TodoAddEdit(int editId)
        {
            InitializeComponent();
            DataContext = new TodoAddEditViewModel(this, new SmartWeeklyContext(), editId);
        }
    }
}
