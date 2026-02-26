using Microsoft.Extensions.DependencyInjection;
using SmartWeekly.DBContext;
using SmartWeekly.ViewModels.Pages.UserPages;
using System.Windows;

namespace SmartWeekly.Views.Pages.UserPages
{
    /// <summary>
    /// UserAddEdit.xaml 的交互逻辑
    /// </summary>
    public partial class UserAddEdit : Window
    {
        public UserAddEdit(int editId)
        {
            InitializeComponent();
            DataContext = new UserAddEditViewModel(this, App.Current.Services.GetService<SmartWeeklyContext>(), editId);
        }
    }
}
