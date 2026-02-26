using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SmartWeekly.DBContext;
using SmartWeekly.Helpers;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;

namespace SmartWeekly.ViewModels
{
    public class LoginViewModel : ObservableObject
    {
        private readonly Window win;
        private readonly SmartWeeklyContext context;

        public LoginViewModel(Window win, SmartWeeklyContext context)
        {
            this.win = win;
            this.context = context;
        }

        private string userName = "admin";
        public string UserName
        {
            get => userName;
            set => SetProperty(ref userName, value);
        }

        private string password = "admin123";
        public string Password
        {
            get => password;
            set => SetProperty(ref password, value);
        }

        public RelayCommand LoginCommand
        {
            get
            {
                return new RelayCommand(() =>
                {
                    Regex userNameReg = new Regex("^[a-zA-Z][a-zA-Z0-9_]{4,15}$");
                    if (!userNameReg.IsMatch(UserName))
                    {
                        HandyControl.Controls.MessageBox.Show("用户名不合法！\n用户名要求：\n字母开头！\n长度在5~16之间！\n只能包含字母、数字和下划线！", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    Regex passwordReg = new Regex("^[a-zA-Z]\\w{5,17}$");
                    if (!passwordReg.IsMatch(Password))
                    {
                        HandyControl.Controls.MessageBox.Show("密码不合法！密码要求：\n以字母开头！\n长度在6~18之间！\n只能包含字母、数字和下划线", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    var query = context.Users.Where(x => x.UserName == UserName && x.Password == Password);
                    if (query.Count() != 1)
                    {
                        HandyControl.Controls.MessageBox.Show("用户名或密码有误！\n或者用户名重复！\n请联系管理员！", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    LoginInfo.CurrentUser = query.ToList()[0];
                    win.DialogResult = true;
                });
            }
        }


    }
}
