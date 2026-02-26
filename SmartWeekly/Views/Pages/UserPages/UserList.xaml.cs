using Microsoft.Extensions.DependencyInjection;
using SmartWeekly.ViewModels.Pages.UserPages;
using System.Windows.Controls;

namespace SmartWeekly.Views.Pages.UserPages
{
    /// <summary>
    /// UserList.xaml 的交互逻辑
    /// </summary>
    public partial class UserList : UserControl
    {
        public UserList()
        {
            InitializeComponent();
            // 疑问：只是从IOC容器中拿到了VM，没有明确看到如何向VM传递数据库上下文呀？IOC容器帮你传递的。帮你自动传递的前提：你需要的对象必须在IOC容器中。
            DataContext = App.Current.Services.GetService<UserListViewModel>();
        }

    }
}
