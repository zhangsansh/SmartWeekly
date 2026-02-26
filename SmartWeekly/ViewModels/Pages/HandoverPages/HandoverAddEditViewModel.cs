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

namespace SmartWeekly.ViewModels.Pages.HandoverPages
{
    public class HandoverAddEditViewModel : ObservableObject
    {
        private readonly Window win;
        private readonly SmartWeeklyContext context;
        private readonly int editId;

        public HandoverAddEditViewModel(Window win, SmartWeeklyContext context, int editId)
        {
            this.win = win;
            this.context = context;
            this.editId = editId;

            if (editId == 0)
            {
                WindowTitle = "任务类型添加";
                ButtonContent = "添加";
                Model = new TodoType() { TodoTypeName = "" };
            }
            else
            {
                WindowTitle = "任务类型编辑";
                ButtonContent = "保存";
                Model = context.TodoTypes.Find(editId);
            }
        }

        private string windowTitle = "任务类型添加";
        public string WindowTitle
        {
            get => windowTitle;
            set => SetProperty(ref windowTitle, value);
        }

        private TodoType model = new TodoType();
        public TodoType Model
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
                    Regex userNameReg = new Regex("^\\S(.*\\S)?$");
                    if (!userNameReg.IsMatch(Model.TodoTypeName))
                    {
                        HandyControl.Controls.MessageBox.Show("任务类型名称不能为空", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    if (editId == 0)
                    {
                        int count = context.TodoTypes.Where(u => u.TodoTypeName == Model.TodoTypeName).Count();
                        if (count > 0)
                        {
                            HandyControl.Controls.MessageBox.Show("任务类型名称重复！", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }
                        context.Entry(Model).State = EntityState.Added;
                    }
                    else
                    {
                        int count = context.TodoTypes.Where(u => u.TodoTypeName == Model.TodoTypeName && u.TodoTypeId != Model.TodoTypeId).Count();
                        if (count > 0)
                        {
                            HandyControl.Controls.MessageBox.Show("任务类型名称重复！", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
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
