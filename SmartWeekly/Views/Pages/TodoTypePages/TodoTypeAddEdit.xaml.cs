using SmartWeekly.DBContext;
using SmartWeekly.ViewModels.Pages.TodoTypePages;
using System.Windows;

namespace SmartWeekly.Views.Pages.TodoTypePages
{
    /// <summary>
    /// TodoTypeAddEdit.xaml 的交互逻辑
    /// </summary>
    public partial class TodoTypeAddEdit : Window
    {
        public TodoTypeAddEdit(int editId)
        {
            InitializeComponent();
            DataContext = new TodoTypeAddEditViewModel(this, new SmartWeeklyContext(), editId);
        }
    }
}
