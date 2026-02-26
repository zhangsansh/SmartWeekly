using SmartWeekly.DBContext;
using SmartWeekly.ViewModels;
using System.Windows.Controls;

namespace SmartWeekly.Views.Pages
{
    /// <summary>
    /// PersonalWorktop.xaml 的交互逻辑
    /// </summary>
    public partial class PersonalWorktop : UserControl
    {
        public PersonalWorktop()
        {
            InitializeComponent();
            DataContext = new PersonalWorktopViewModel(this, new SmartWeeklyContext());
        }
    }
}
