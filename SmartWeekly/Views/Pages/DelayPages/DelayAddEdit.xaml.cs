using SmartWeekly.DBContext;
using SmartWeekly.ViewModels.Pages.DelayPages;
using System.Windows;

namespace SmartWeekly.Views.Pages.DelayPages
{
    /// <summary>
    /// DelayAddEdit.xaml 的交互逻辑
    /// </summary>
    public partial class DelayAddEdit : Window
    {
        public DelayAddEdit(int editId)
        {
            InitializeComponent();
            DataContext = new DelayAddEditViewModel(this, new SmartWeeklyContext(), editId);
        }
    }
}
