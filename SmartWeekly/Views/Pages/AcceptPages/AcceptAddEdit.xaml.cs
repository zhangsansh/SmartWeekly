using SmartWeekly.DBContext;
using SmartWeekly.ViewModels.Pages.AcceptPages;
using System.Windows;

namespace SmartWeekly.Views.Pages.AcceptPages
{
    /// <summary>
    /// AcceptAddEdit.xaml 的交互逻辑
    /// </summary>
    public partial class AcceptAddEdit : Window
    {
        public AcceptAddEdit(int editId)
        {
            InitializeComponent();
            DataContext = new AcceptAddEditViewModel(this, new SmartWeeklyContext(), editId);
        }
    }
}
