using Microsoft.Extensions.DependencyInjection;
using SmartWeekly.ViewModels.Pages.FeedbackPages;
using System.Windows.Controls;

namespace SmartWeekly.Views.Pages.FeedbackPages
{
    /// <summary>
    /// FeedbackList.xaml 的交互逻辑
    /// </summary>
    public partial class FeedbackList : UserControl
    {
        public FeedbackList()
        {
            InitializeComponent();
            DataContext = App.Current.Services.GetService<FeedbackListViewModel>();
        }
    }
}
