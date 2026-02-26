using Microsoft.Extensions.DependencyInjection;
using SmartWeekly.ViewModels.Pages.DelayPages;
using System.Windows.Controls;

namespace SmartWeekly.Views.Pages.DelayPages
{
    /// <summary>
    /// DelayList.xaml 的交互逻辑
    /// </summary>
    public partial class DelayList : UserControl
    {
        public DelayList()
        {
            InitializeComponent();
            DataContext = App.Current.Services.GetService<DelayListViewModel>();
        }
    }
}
