using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SmartWeekly.DBContext;
using SmartWeekly.Helpers;
using SmartWeekly.Models;
using System;
using System.Data.Entity;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;

namespace SmartWeekly.ViewModels.Pages.UserPages
{
    public class UserAddEditViewModel : ObservableObject
    {
        private readonly Window win;
        private readonly SmartWeeklyContext context;
        private readonly int editId;

        public UserAddEditViewModel(Window win, SmartWeeklyContext context, int editId)
        {
            this.win = win;
            this.context = context;
            this.editId = editId;

            if (editId == 0)
            {
                WindowTitle = "用户添加";
                ButtonContent = "添加";
                Model = new User();
            }
            else
            {
                WindowTitle = "用户编辑";
                ButtonContent = "保存";
                Model = context.Users.Find(editId);
            }
        }

        private string windowTitle = "用户添加";
        public string WindowTitle
        {
            get => windowTitle;
            set => SetProperty(ref windowTitle, value);
        }

        private User model = new User();
        public User Model
        {
            get => model;
            set => SetProperty(ref model, value);
        }

        private string buttonContent = "添加";
        public string ButtonContent
        {
            get => buttonContent;
            set => SetProperty(ref buttonContent, value);
        }

        public RelayCommand SaveCommand
        {
            get
            {
                return new RelayCommand(() =>
                {
                    Regex userNameReg = new Regex("^[a-zA-Z][a-zA-Z0-9_]{4,15}$");
                    if (Model.UserName == null || !userNameReg.IsMatch(Model.UserName))
                    {
                        HandyControl.Controls.MessageBox.Show("用户名称不合法！\n用户名称要求：\n字母开头！\n长度在5~16之间！\n只能包含字母、数字和下划线！", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    Regex passwordReg = new Regex("^[a-zA-Z]\\w{5,17}$");
                    if (Model.Password == null || !passwordReg.IsMatch(Model.Password.ToString()))
                    {
                        HandyControl.Controls.MessageBox.Show("密码不合法！密码要求：\n以字母开头！\n长度在6~18之间！\n只能包含字母、数字和下划线", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    if (editId == 0)
                    {
                        int count = context.Users.Where(u => u.UserName == Model.UserName).Count();
                        if (count > 0)
                        {
                            HandyControl.Controls.MessageBox.Show("用户名称重复！", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }
                        context.Entry(Model).State = EntityState.Added;
                    }
                    else
                    {
                        int count = context.Users.Where(u => u.UserName == Model.UserName && u.UserId != Model.UserId).Count();
                        if (count > 0)
                        {
                            HandyControl.Controls.MessageBox.Show("用户名称重复！", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }
                        context.Entry(Model).State = EntityState.Modified;
                        Model.LastUpdateUserId = LoginInfo.CurrentUser.UserId;
                        Model.LastUpdateTime = DateTime.Now;
                    }
                    int row = context.SaveChanges();
                    if (row > 0) win.DialogResult = true;
                });
            }
        }
    }
}
