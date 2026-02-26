using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HandyControl.Data;
using Microsoft.Win32;
using NPOI.SS.Formula.Functions;
using SmartWeekly.DBContext;
using SmartWeekly.Helpers;
using SmartWeekly.Models;
using SmartWeekly.Models.DTO;
using SmartWeekly.UserControls;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace SmartWeekly.ViewModels.Pages.TodoPages
{
    public class TodoListViewModel : ObservableObject
    {
        private readonly SmartWeeklyContext context;
        public TodoListViewModel(SmartWeeklyContext context)
        {
            this.context = context;
            TodoTypes = DataDictionaryHelper.GetTodoType();
        }

        #region 分页属性
        private int page = 1;
        public int Page
        {
            get => page;
            set => SetProperty(ref page, value);
        }

        private int pageSize = 10;
        public int PageSize
        {
            get => pageSize;
            set => SetProperty(ref pageSize, value);
        }

        private int totalPage = 1;
        public int TotalPage
        {
            get => totalPage;
            set => SetProperty(ref totalPage, value);
        }
        #endregion

        private string headerTitle = "任务下达--->查询条件";
        public string HeaderTitle
        {
            get => headerTitle;
            set => SetProperty(ref headerTitle, value);
        }

        private bool isSelected = false;
        public bool IsSelected
        {
            get => isSelected;
            set => SetProperty(ref isSelected, value);
        }

        #region 查询条件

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

        private string todoName = string.Empty;
        public string TodoName
        {
            get => todoName;
            set => SetProperty(ref todoName, value);
        }

        private string leaderName = string.Empty;
        public string LeaderName
        {
            get => leaderName;
            set => SetProperty(ref leaderName, value);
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

        private string statusName = "全部";
        public string StatusName
        {
            get => statusName;
            set => SetProperty(ref statusName, value);
        }

        private DateTime? startTime1;
        public DateTime? StartTime1
        {
            get => startTime1;
            set => SetProperty(ref startTime1, value);
        }

        private DateTime? startTime2;
        public DateTime? StartTime2
        {
            get => startTime2;
            set => SetProperty(ref startTime2, value);
        }

        private DateTime? endTime1;
        public DateTime? EndTime1
        {
            get => endTime1;
            set => SetProperty(ref endTime1, value);
        }

        private DateTime? endTime2;
        public DateTime? EndTime2
        {
            get => endTime2;
            set => SetProperty(ref endTime2, value);
        }

        private DateTime? createTimeStart;
        public DateTime? CreateTimeStart
        {
            get => createTimeStart;
            set => SetProperty(ref createTimeStart, value);
        }

        private DateTime? createTimeEnd;
        public DateTime? CreateTimeEnd
        {
            get => createTimeEnd;
            set => SetProperty(ref createTimeEnd, value);
        }

        #endregion

        private List<TodoDTO> lists;
        public List<TodoDTO> Lists
        {
            get => lists;
            set => SetProperty(ref lists, value);
        }

        private List<TodoRowViewModel> models=new List<TodoRowViewModel>();
        public List<TodoRowViewModel> Models
        {
            get => models;
            set => SetProperty(ref models, value);
        }

        private IList selectedItems;
        public IList SelectedItems
        {
            get => selectedItems;
            set => SetProperty(ref selectedItems, value);
        }

        public RelayCommand SearchCommand
        {
            get
            {
                return new RelayCommand(() =>
                {
                    Page = 1;
                    GetList();
                });
            }
        }

        public RelayCommand<FunctionEventArgs<int>> PageUpdatedCommand
        {
            get
            {
                return new RelayCommand<FunctionEventArgs<int>>((obj) =>
                {
                    Page = obj.Info;
                    GetList();
                });
            }
        }

        private void GetList()
        {
            var query = from item1 in context.Todos
                        join item2 in context.TodoTypes on item1.TodoTypeId equals item2.TodoTypeId
                        join item3 in context.Users on item1.LeaderId equals item3.UserId
                        join item4 in context.Users on item1.AcceptId equals item4.UserId
                        join item5 in context.Users on item1.CreateUserId equals item5.UserId
                        join item6 in context.Users on item1.LastUpdateUserId equals item6.UserId into result2
                        from item6 in result2.DefaultIfEmpty(null)
                        select new TodoDTO
                        {
                            TodoId = item1.TodoId,
                            TodoName = item1.TodoName,
                            TodoTypeId = item1.TodoTypeId,
                            TodoTypeName = item2.TodoTypeName,
                            LeaderId = item1.LeaderId,
                            LeaderName = item3.UserName,
                            AcceptId = item1.AcceptId,
                            AcceptName = item4.UserName,
                            Priority = item1.Priority,
                            PriorityName = item1.Priority == 0 ? "低" : (item1.Priority == 1 ? "中" : "高"),
                            StartTime = item1.StartTime,
                            EndTime = item1.EndTime,
                            TodoStatus = item1.TodoStatus,
                            TodoStatusName = item1.TodoStatus == 0 ? "未开始" : (item1.TodoStatus == 1 ? "正常进行中" : "正常完成"),
                            Attachment = item1.Attachment,
                            Image = item1.Image,
                            TodoDetail = item1.TodoDetail,
                            Plan = item1.Plan,
                            Status = item1.Status,
                            StatusName = item1.Status == 0 ? "正常" : "删除",
                            CreateUserId = item1.CreateUserId,
                            CreateUserName = item5.UserName,
                            CreateTime = item1.CreateTime,
                            LastUpdateUserId = item1.LastUpdateUserId != null ? item1.LastUpdateUserId : 0,
                            LastUpdateUserName = item6 != null ? item6.UserName : "",
                            LastUpdateTime = item1.LastUpdateTime,
                        };
            // 分页查询
            int skipCount = (Page - 1) * PageSize;
            int takeCount = PageSize;
            Lists = query.Where(Condition).OrderByDescending(item => item.TodoId).Skip(skipCount).Take(takeCount).ToList();

            // 总数量 和 总页码
            int totalCount = query.Where(Condition).Count();
            TotalPage = totalCount % takeCount == 0 ? totalCount / takeCount : totalCount / takeCount + 1;

            // 扩展一下Models，添加一列来控制弹出层。
            Models = new List<TodoRowViewModel>();
            foreach (TodoDTO item in Lists)
            {
                TodoRowViewModel trvm = new TodoRowViewModel(item);
                trvm.IsPopupOpen = false;
                Models.Add(trvm);
            }
        }

        public RelayCommand<TodoRowViewModel> PopupOpenCommand
        {
            get
            {
                return new RelayCommand<TodoRowViewModel>((row) =>
                {
                    row.IsPopupOpen = !row.IsPopupOpen;
                });
            }
        }


        private bool Condition(TodoDTO m)
        {
            bool condition1 = true;
            if (TodoTypeName != "全部") condition1 = m.TodoTypeName == TodoTypeName;

            bool condition2 = true;
            if (!string.IsNullOrWhiteSpace(TodoName)) condition2 = m.TodoName.Contains(TodoName);

            bool condition3 = true;
            if (!string.IsNullOrWhiteSpace(LeaderName)) condition3 = m.LeaderName.Contains(LeaderName);

            bool condition4 = true;
            if (PriorityName != "全部") condition4 = m.PriorityName == PriorityName;

            bool condition5 = true;
            if (StatusName != "全部") condition5 = m.StatusName == StatusName;

            bool condition6 = true;
            if (TodoStatusName != "全部") condition6 = m.TodoStatusName == TodoStatusName;

            bool condition7 = true;
            if (StartTime1.HasValue)
                condition7 = m.StartTime >= Convert.ToDateTime(StartTime1.Value.ToString("yyyy-MM-dd") + " 00:00:00");

            bool condition8 = true;
            if (StartTime2.HasValue)
                condition8 = m.StartTime <= Convert.ToDateTime(StartTime2.Value.ToString("yyyy-MM-dd") + " 23:59:59");

            bool condition9 = true;
            if (EndTime1.HasValue)
                condition9 = m.EndTime >= Convert.ToDateTime(EndTime1.Value.ToString("yyyy-MM-dd") + " 00:00:00");

            bool condition10 = true;
            if (EndTime2.HasValue)
                condition10 = m.EndTime <= Convert.ToDateTime(EndTime2.Value.ToString("yyyy-MM-dd") + " 23:59:59");

            bool condition11 = true;
            if (CreateTimeStart.HasValue)
                condition11 = m.CreateTime >= Convert.ToDateTime(CreateTimeStart.Value.ToString("yyyy-MM-dd") + " 00:00:00");

            bool condition12 = true;
            if (CreateTimeEnd.HasValue)
                condition12 = m.CreateTime <= Convert.ToDateTime(CreateTimeEnd.Value.ToString("yyyy-MM-dd") + " 23:59:59");

            return condition1 && condition2 && condition3 && condition4 && condition5 && condition6 && condition7 && condition8 && condition9 && condition10 && condition11 && condition12;
        }

        public RelayCommand<object> AddEditCommand
        {
            get
            {
                return new RelayCommand<object>((obj) =>
                {
                    bool success = int.TryParse(obj.ToString(), out int editId);
                    if (!success) return;

                    Type type = Type.GetType("SmartWeekly.Views.Pages.TodoPages.TodoAddEdit");
                    var win = (Window)Activator.CreateInstance(type, editId);
                    if (win.ShowDialog() == true)
                    {
                        GetList();
                    }
                });
            }
        }

        public RelayCommand<object> DeleteCommand
        {
            get
            {
                return new RelayCommand<object>((obj) =>
                {
                    bool success = int.TryParse(obj.ToString(), out int editId);
                    if (!success) return;

                    MessageBoxResult mbr = HandyControl.Controls.MessageBox.Show("你确实要删除此条数据吗？", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question);
                    if (mbr != MessageBoxResult.Yes) return;

                    var m = context.Todos.Find(editId);
                    if (m == null) return;

                    context.Entry(m).State = EntityState.Modified;
                    m.Status = 1;
                    m.LastUpdateUserId = LoginInfo.CurrentUser.UserId;
                    m.LastUpdateTime = DateTime.Now;
                    int row = context.SaveChanges();
                    if (row > 0)
                    {
                        GetList();
                    }
                });
            }
        }

        public RelayCommand<SelectionChangedEventArgs> SelectionChangedCommand
        {
            get
            {
                return new RelayCommand<SelectionChangedEventArgs>((e) =>
                {
                    SelectedItems = (e.Source as MyDataGrid).SelectedItems;
                });
            }
        }

        public RelayCommand<object> DeleteMoreCommand
        {
            get
            {
                return new RelayCommand<object>((obj) =>
                {
                    int count = 0;
                    if (SelectedItems != null)
                        count = SelectedItems.AsQueryable().Cast<TodoDTO>().Where(u => u.Status != 1).Count();

                    if (count == 0)
                    {
                        HandyControl.Controls.MessageBox.Show("请选择要批量删除的数据！\n并且已经删除过的不必删除！", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    MessageBoxResult mbr = HandyControl.Controls.MessageBox.Show("你确实要删除选中的数据吗？", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question);
                    if (mbr != MessageBoxResult.Yes) return;

                    foreach (TodoDTO item in SelectedItems)
                    {
                        if (item.Status == 1) continue;
                        var m = context.Todos.Find(item.TodoId);
                        context.Entry(m).State = EntityState.Modified;
                        m.Status = 1;
                        m.LastUpdateUserId = LoginInfo.CurrentUser.UserId;
                        m.LastUpdateTime = DateTime.Now;
                        context.SaveChanges();
                    }
                    GetList();
                });
            }
        }

        public RelayCommand ExportCommand
        {
            get
            {
                return new RelayCommand(() =>
                {
                    if (Models.Count == 0)
                    {
                        HandyControl.Controls.MessageBox.Show("暂无数据需要导出！", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    SaveFileDialog dialog = new SaveFileDialog();
                    dialog.Filter = "Excel(*.xlsx)|*.xlsx|Excel 97-2003(*.xls)|*.xls";
                    dialog.Title = "保存Excel";
                    dialog.FileName = "任务下达列表.xlsx";
                    if (dialog.ShowDialog() == true)
                    {
                        try
                        {
                            DataTable dt = DataTableToListHelper<TodoDTO>.ListToDataTable(Lists);
                            dt.Columns["TodoId"].ColumnName = "任务编号";
                            dt.Columns["TodoName"].ColumnName = "任务名称";
                            dt.Columns["TodoTypeId"].ColumnName = "任务类型编号";
                            dt.Columns["TodoTypeName"].ColumnName = "任务类型名称";
                            dt.Columns["LeaderId"].ColumnName = "负责人编号";
                            dt.Columns["LeaderName"].ColumnName = "负责人名称";
                            dt.Columns["AcceptId"].ColumnName = "任务验收人编号";
                            dt.Columns["AcceptName"].ColumnName = "任务验收人名称";
                            dt.Columns["Priority"].ColumnName = "任务优先级编号";
                            dt.Columns["PriorityName"].ColumnName = "任务优先级名称";
                            dt.Columns["StartTime"].ColumnName = "任务开始时间";
                            dt.Columns["EndTime"].ColumnName = "任务结束时间";
                            dt.Columns["TodoStatus"].ColumnName = "任务状态编号";
                            dt.Columns["TodoStatusName"].ColumnName = "任务状态名称";
                            dt.Columns["Attachment"].ColumnName = "附件";
                            dt.Columns["Image"].ColumnName = "图片";
                            dt.Columns["TodoDetail"].ColumnName = "任务详情";
                            dt.Columns["Plan"].ColumnName = "任务执行计划";
                            dt.Columns["Status"].ColumnName = "数据状态";
                            dt.Columns["StatusName"].ColumnName = "数据状态名称";
                            dt.Columns["CreateUserId"].ColumnName = "创建人";
                            dt.Columns["CreateUserName"].ColumnName = "创建人名称";
                            dt.Columns["CreateTime"].ColumnName = "创建时间";
                            dt.Columns["LastUpdateUserId"].ColumnName = "最后一次修改人";
                            dt.Columns["LastUpdateUserName"].ColumnName = "最后一次修改人名称";
                            dt.Columns["LastUpdateTime"].ColumnName = "最后一次修改时间";
                            ExcelHelper.ExportToExcel(dt, dialog.FileName);

                            MessageBoxResult mbr = HandyControl.Controls.MessageBox.Show("导出成功，是否打开文件？", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question);
                            if (mbr != MessageBoxResult.Yes) return;
                            Process.Start("explorer.exe", dialog.FileName);
                        }
                        catch (Exception ex)
                        {
                            HandyControl.Controls.MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                });
            }
        }

        public RelayCommand<object> DetailCommand
        {
            get
            {
                return new RelayCommand<object>((obj) =>
                {
                    bool success = int.TryParse(obj.ToString(), out int editId);
                    if (!success) return;

                });
            }
        }

        public RelayCommand<object> PlanCommand
        {
            get
            {
                return new RelayCommand<object>((obj) =>
                {
                    bool success = int.TryParse(obj.ToString(), out int editId);
                    if (!success) return;

                });
            }
        }

        public RelayCommand<object> FeedbackCommand
        {
            get
            {
                return new RelayCommand<object>((obj) =>
                {
                    bool success = int.TryParse(obj.ToString(), out int editId);
                    if (!success) return;

                });
            }
        }

        public RelayCommand<object> AcceptCommand
        {
            get
            {
                return new RelayCommand<object>((obj) =>
                {
                    bool success = int.TryParse(obj.ToString(), out int editId);
                    if (!success) return;

                });
            }
        }

        public RelayCommand<object> HastenCommand
        {
            get
            {
                return new RelayCommand<object>((obj) =>
                {
                    bool success = int.TryParse(obj.ToString(), out int editId);
                    if (!success) return;

                });
            }
        }

        public RelayCommand<object> HandoverCommand
        {
            get
            {
                return new RelayCommand<object>((obj) =>
                {
                    bool success = int.TryParse(obj.ToString(), out int editId);
                    if (!success) return;

                });
            }
        }
    }
}
