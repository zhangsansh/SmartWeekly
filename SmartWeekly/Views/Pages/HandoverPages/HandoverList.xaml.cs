using Microsoft.Extensions.DependencyInjection;
using SmartWeekly.ViewModels.Pages.HandoverPages;
using System.Windows.Controls;

namespace SmartWeekly.Views.Pages.HandoverPages
{
    /// <summary>
    /// HandoverList.xaml 的交互逻辑
    /// </summary>
    public partial class HandoverList : UserControl
    {
        public HandoverList()
        {
            InitializeComponent();
            DataContext = App.Current.Services.GetService<HandoverListViewModel>();
        }
    }
}
