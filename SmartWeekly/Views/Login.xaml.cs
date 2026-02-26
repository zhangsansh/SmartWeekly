using SmartWeekly.DBContext;
using SmartWeekly.ViewModels;
using System.Windows;

namespace SmartWeekly.Views
{
    /// <summary>
    /// Login.xaml 的交互逻辑
    /// </summary>
    public partial class Login : Window
    {
        public Login()
        {
            InitializeComponent();
            this.DataContext = new LoginViewModel(this, new SmartWeeklyContext());
        }
    }
}
