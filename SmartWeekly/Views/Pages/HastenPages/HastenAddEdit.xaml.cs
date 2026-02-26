using SmartWeekly.DBContext;
using SmartWeekly.ViewModels.Pages.HastenPages;
using System.Windows;

namespace SmartWeekly.Views.Pages.HastenPages
{
    /// <summary>
    /// HastenAddEdit.xaml 的交互逻辑
    /// </summary>
    public partial class HastenAddEdit : Window
    {
        public HastenAddEdit(int editId)
        {
            InitializeComponent();
            DataContext = new HastenAddEditViewModel(this, new SmartWeeklyContext(), editId);
        }
    }
}
