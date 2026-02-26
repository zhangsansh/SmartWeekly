using CommunityToolkit.Mvvm.ComponentModel;
using SmartWeekly.DBContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace SmartWeekly.ViewModels
{
    public class PersonalWorktopViewModel : ObservableObject
    {
        private readonly UserControl win;
        private readonly SmartWeeklyContext context;

        public PersonalWorktopViewModel(UserControl win, SmartWeeklyContext context)
        {
            this.win = win;
            this.context = context;
        }
    }
}
