using Microsoft.Extensions.DependencyInjection;
using SmartWeekly.ViewModels.Pages.AcceptPages;
using System.Windows.Controls;

namespace SmartWeekly.Views.Pages.AcceptPages
{
    /// <summary>
    /// AcceptList.xaml 的交互逻辑
    /// </summary>
    public partial class AcceptList : UserControl
    {
        public AcceptList()
        {
            InitializeComponent();
            DataContext = App.Current.Services.GetService<AcceptListViewModel>();
        }
    }
}
