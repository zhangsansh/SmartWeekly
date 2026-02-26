using SmartWeekly.DBContext;
using SmartWeekly.ViewModels.Pages.FeedbackPages;
using System.Windows;

namespace SmartWeekly.Views.Pages.FeedbackPages
{
    /// <summary>
    /// FeedbackAddEdit.xaml 的交互逻辑
    /// </summary>
    public partial class FeedbackAddEdit : Window
    {
        public FeedbackAddEdit(int editId)
        {
            InitializeComponent();
            DataContext = new FeedbackAddEditViewModel(this, new SmartWeeklyContext(), editId);
        }
    }
}
