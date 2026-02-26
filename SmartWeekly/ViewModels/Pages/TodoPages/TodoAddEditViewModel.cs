using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using SmartWeekly.DBContext;
using SmartWeekly.Helpers;
using SmartWeekly.Models;
using SmartWeekly.Models.DTO;
using SmartWeekly.Views.Pages.UserPages;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;

namespace SmartWeekly.ViewModels.Pages.TodoPages
{
    public class TodoAddEditViewModel : ObservableObject
    {
        private readonly System.Windows.Window win;
        private readonly SmartWeeklyContext context;
        private readonly int editId;

        public TodoAddEditViewModel(System.Windows.Window win, SmartWeeklyContext context, int editId)
        {
            this.win = win;
            this.context = context;
            this.editId = editId;
            TodoTypes = DataDictionaryHelper.GetTodoType();

            if (editId == 0)
            {
                WindowTitle = "任务下达添加";
                ButtonContent = "添加";
                TodoStatusName = "未开始";
                IsEdit = false;
                Model = new Todo() { TodoName = "", StartTime = DateTime.Now, EndTime = DateTime.Now };
                TodoTypeName = "全部";
                PriorityName = "全部";
                Leader = null;
                Coworkers = new List<UserDTO>();
                Accept = null;
            }
            else
            {
                WindowTitle = "任务下达编辑";
                ButtonContent = "保存";
                IsEdit = true;

                Model = context.Todos.Find(editId);

                TodoTypeName = DataDictionaryHelper.GetTodoTypeName(model.TodoTypeId);
                PriorityName = DataDictionaryHelper.GetPriorityName(model.Priority);
                TodoStatusName = DataDictionaryHelper.GetTodoStatusName(model.TodoStatus);

                Leader = DataDictionaryHelper.GetUserDTO(Model.LeaderId);
                Coworkers = DataDictionaryHelper.GetListUserDTO(Model.TodoId);
                Accept = DataDictionaryHelper.GetUserDTO(Model.AcceptId);
            }
        }

        private string windowTitle = "任务类型添加";
        public string WindowTitle
        {
            get => windowTitle;
            set => SetProperty(ref windowTitle, value);
        }

        private Todo model = new Todo();
        public Todo Model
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

        private bool isEdit = false;
        public bool IsEdit
        {
            get => isEdit;
            set => SetProperty(ref isEdit, value);
        }

        private List<TodoType> todoTypes;
        public List<TodoType> TodoTypes
        {
            get => todoTypes;
            set => SetProperty(ref todoTypes, value);
        }

        private string todoTypeName = "全部";
        public string TodoTypeName
        {
            get => todoTypeName;
            set => SetProperty(ref todoTypeName, value);
        }

        private string priorityName = "全部";
        public string PriorityName
        {
            get => priorityName;
            set => SetProperty(ref priorityName, value);
        }

        private string todoStatusName = "全部";
        public string TodoStatusName
        {
            get => todoStatusName;
            set => SetProperty(ref todoStatusName, value);
        }

        private UserDTO leader = null;
        public UserDTO Leader
        {
            get => leader;
            set => SetProperty(ref leader, value);
        }

        private UserDTO accept = null;
        public UserDTO Accept
        {
            get => accept;
            set => SetProperty(ref accept, value);
        }

        private List<UserDTO> coworkers = new List<UserDTO>();
        public List<UserDTO> Coworkers
        {
            get => coworkers;
            set => SetProperty(ref coworkers, value);
        }

        public RelayCommand<string> SelectCommand
        {
            get
            {
                return new RelayCommand<string>((obj) =>
                {
                    // 从IOC容器中拿一个窗体  其实拿UserControl
                    var userListWindow = App.Current.Services.GetService<UserList>();
                    userListWindow.Margin = new Thickness(10);

                    // 弹出一个对话框
                    SelectedUserHelper.PopupWindow = new System.Windows.Window
                    {
                        Content = userListWindow,
                        WindowStyle = WindowStyle.ToolWindow,
                        WindowStartupLocation = WindowStartupLocation.CenterScreen,
                        Width = 1000,
                        Height = 600,
                    };


                    if (SelectedUserHelper.PopupWindow.ShowDialog() == true)
                    {
                        SelectedUserHelper.PopupWindow = null;

                        if (obj == "Leader")
                        {
                            Leader = SelectedUserHelper.SelectedUser;
                        }
                        else if (obj == "Accept")
                        {
                            Accept = SelectedUserHelper.SelectedUser;
                        }
                        else if (obj == "Coworker")
                        {
                            int index = Coworkers.FindIndex(u => u.UserId == SelectedUserHelper.SelectedUser.UserId);
                            if (index == -1)
                            {
                                // 提醒：Add()更改的不是List整体，是列表其中的一项
                                Coworkers.Add(SelectedUserHelper.SelectedUser);
                                // 关键，提醒：定义数据源时，是对Coworkers这个整体的变化，才支持通知，如果只是给其中添加一项，是不支持通知的。
                                Coworkers = new List<UserDTO>(Coworkers);
                            }
                        }
                    }
                });
            }
        }

        public RelayCommand<string> ReSelectCommand
        {
            get
            {
                return new RelayCommand<string>((obj) =>
                {
                    if (obj == "Leader")
                    {
                        Leader = null;
                    }
                    else if (obj == "Accept")
                    {
                        Accept = null;
                    }
                    else if (obj == "Coworker")
                    {
                        Coworkers = new List<UserDTO>();
                    }
                });
            }
        }

        public RelayCommand AttachmentCommand
        {
            get
            {
                return new RelayCommand(() => { });
            }
        }

        public RelayCommand ImageCommand
        {
            get
            {
                return new RelayCommand(() => { });
            }
        }

        public RelayCommand SaveCommand
        {
            get
            {
                return new RelayCommand(() =>
                {
                    Regex userNameReg = new Regex("^\\S(.*\\S)?$");
                    if (!userNameReg.IsMatch(Model.TodoName))
                    {
                        HandyControl.Controls.MessageBox.Show("任务名称不能为空", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    if (TodoTypeName == "全部")
                    {
                        HandyControl.Controls.MessageBox.Show("请选择任务类型！", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    if (Leader == null)
                    {
                        HandyControl.Controls.MessageBox.Show("请选择任务负责人！", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    if (Accept == null)
                    {
                        HandyControl.Controls.MessageBox.Show("请选择任务验收人！", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    if (PriorityName == "全部")
                    {
                        HandyControl.Controls.MessageBox.Show("请选择任务优先级！", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    var dpStartTime = win.FindName("dpStartTime") as System.Windows.Controls.DatePicker;
                    if (string.IsNullOrWhiteSpace(Model.StartTime.ToString()) || string.IsNullOrWhiteSpace(dpStartTime.Text))
                    {
                        HandyControl.Controls.MessageBox.Show("请选择任务开始时间！", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    var dpEndTime = win.FindName("dpEndTime") as System.Windows.Controls.DatePicker;
                    if (string.IsNullOrWhiteSpace(Model.EndTime.ToString()) || string.IsNullOrWhiteSpace(dpEndTime.Text))
                    {
                        HandyControl.Controls.MessageBox.Show("请选择任务结束时间！", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    if (Model.EndTime < Model.StartTime)
                    {
                        HandyControl.Controls.MessageBox.Show("任务结束时间必须大于任务开始时间！", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    if (TodoStatusName == "全部")
                    {
                        HandyControl.Controls.MessageBox.Show("请选择任务状态！", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }


                    model.TodoTypeId = DataDictionaryHelper.GetTodoTypeId(TodoTypeName);
                    model.LeaderId = Leader.UserId;

                    model.AcceptId = Accept.UserId;
                    model.Priority = DataDictionaryHelper.GetPriority(PriorityName);
                    model.TodoStatus = DataDictionaryHelper.GetTodoStatus(TodoStatusName);

                    if (editId == 0)
                    {
                        int count = context.Todos.Where(u => u.TodoName == Model.TodoName).Count();
                        if (count > 0)
                        {
                            HandyControl.Controls.MessageBox.Show("任务名称重复！", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }

                        #region 先添加任务下达
                        Model.Plan = "暂无执行计划";
                        context.Entry(Model).State = EntityState.Added;
                        int row = context.SaveChanges();
                        if (row > 0) win.DialogResult = true;
                        #endregion

                        #region 再处理任务协作人
                        foreach (UserDTO item in Coworkers)
                        {
                            Coworker newCoworker = new Coworker()
                            {
                                TodoId = Model.TodoId,
                                CoworkerId = item.UserId,
                            };
                            context.Entry(newCoworker).State = EntityState.Added;
                            context.SaveChanges();
                        }
                        #endregion
                    }
                    else
                    {
                        int count = context.Todos.Where(u => u.TodoName == Model.TodoName && u.TodoId != Model.TodoId).Count();
                        if (count > 0)
                        {
                            HandyControl.Controls.MessageBox.Show("任务名称重复！", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }

                        #region 先处理协作人
                        List<Coworker> oldCoworkerList = context.Coworkers.Where(c => c.TodoId == editId).ToList();
                        foreach (var item in oldCoworkerList)
                        {
                            context.Entry(item).State = EntityState.Deleted;
                            context.SaveChanges();
                        }

                        foreach (UserDTO item in Coworkers)
                        {
                            Coworker newCoworker = new Coworker()
                            {
                                TodoId = editId,
                                CoworkerId = item.UserId,
                            };
                            context.Entry(newCoworker).State = EntityState.Added;
                            context.SaveChanges();
                        }
                        #endregion

                        #region 再修改任务下达
                        context.Entry(Model).State = EntityState.Modified;
                        Model.LastUpdateUserId = LoginInfo.CurrentUser.UserId;
                        Model.LastUpdateTime = DateTime.Now;
                        int row = context.SaveChanges();
                        if (row > 0) win.DialogResult = true;
                        #endregion
                    }
                });
            }
        }


    }
}
