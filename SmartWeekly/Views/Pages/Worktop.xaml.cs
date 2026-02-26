using SmartWeekly.DBContext;
using SmartWeekly.ViewModels;
using System.Windows.Controls;

namespace SmartWeekly.Views.Pages
{
    /// <summary>
    /// Worktop.xaml 的交互逻辑
    /// </summary>
    public partial class Worktop : UserControl
    {
        public Worktop()
        {
            InitializeComponent();
            DataContext = new WorktopViewModel(this, new SmartWeeklyContext());
        }
    }
}
