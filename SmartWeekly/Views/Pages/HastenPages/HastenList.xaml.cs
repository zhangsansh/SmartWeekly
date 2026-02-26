using Microsoft.Extensions.DependencyInjection;
using SmartWeekly.ViewModels.Pages.HastenPages;
using System.Windows.Controls;

namespace SmartWeekly.Views.Pages.HastenPages
{
    /// <summary>
    /// HastenList.xaml 的交互逻辑
    /// </summary>
    public partial class HastenList : UserControl
    {
        public HastenList()
        {
            InitializeComponent();
            DataContext = App.Current.Services.GetService<HastenListViewModel>();
        }
    }
}
