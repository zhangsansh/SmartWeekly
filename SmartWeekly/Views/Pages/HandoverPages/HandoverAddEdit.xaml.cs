using SmartWeekly.DBContext;
using SmartWeekly.ViewModels.Pages.HandoverPages;
using System.Windows;

namespace SmartWeekly.Views.Pages.HandoverPages
{
    /// <summary>
    /// HandoverAddEdit.xaml 的交互逻辑
    /// </summary>
    public partial class HandoverAddEdit : Window
    {
        public HandoverAddEdit(int editId)
        {
            InitializeComponent();
            DataContext = new HandoverAddEditViewModel(this, new SmartWeeklyContext(), editId);
        }
    }
}
