using SmartWeekly.ViewModels;
using System.Windows;

namespace SmartWeekly.Views
{
    /// <summary>
    /// Main.xaml 的交互逻辑
    /// </summary>
    public partial class Main : Window
    {
        public Main()
        {
            InitializeComponent();
            this.DataContext = new MainViewModel();
        }
    }
}
