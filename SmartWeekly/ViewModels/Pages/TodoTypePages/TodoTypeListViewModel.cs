using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HandyControl.Data;
using Microsoft.Win32;
using SmartWeekly.DBContext;
using SmartWeekly.Helpers;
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

namespace SmartWeekly.ViewModels.Pages.TodoTypePages
{
    public class TodoTypeListViewModel : ObservableObject
    {
        private readonly SmartWeeklyContext context;
        public TodoTypeListViewModel(SmartWeeklyContext context)
        {
            this.context = context;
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

        private string headerTitle = "任务类型管理--->查询条件";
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

        private string todoTypeName = string.Empty;
        public string TodoTypeName
        {
            get => todoTypeName;
            set => SetProperty(ref todoTypeName, value);
        }

        private string statusName = "全部";
        public string StatusName
        {
            get => statusName;
            set => SetProperty(ref statusName, value);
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

        private List<TodoTypeDTO> models;
        public List<TodoTypeDTO> Models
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
            var query = from item1 in context.TodoTypes
                        join item2 in context.Users on item1.CreateUserId equals item2.UserId
                        join item3 in context.Users on item1.LastUpdateUserId equals item3.UserId into result2
                        from item4 in result2.DefaultIfEmpty(null)
                        select new TodoTypeDTO
                        {
                            TodoTypeId = item1.TodoTypeId,
                            TodoTypeName = item1.TodoTypeName,
                            Status = item1.Status,
                            StatusName = item1.Status == 0 ? "正常" : "删除",
                            CreateUserId = item1.CreateUserId,
                            CreateUserName = item2.UserName,
                            CreateTime = item1.CreateTime,
                            LastUpdateUserId = item1.LastUpdateUserId,
                            LastUpdateUserName = item4 != null ? item4.UserName : "",
                            LastUpdateTime = item1.LastUpdateTime,
                        };
            // 分页查询
            int skipCount = (Page - 1) * PageSize;
            int takeCount = PageSize;
            Models = query.Where(Condition).OrderByDescending(item => item.TodoTypeId).Skip(skipCount).Take(takeCount).ToList();

            // 总数量 和 总页码
            int totalCount = query.Where(Condition).Count();
            TotalPage = totalCount % takeCount == 0 ? totalCount / takeCount : totalCount / takeCount + 1;
        }

        private bool Condition(TodoTypeDTO m)
        {
            bool condition1 = true;
            if (!string.IsNullOrWhiteSpace(TodoTypeName)) condition1 = m.TodoTypeName.Contains(TodoTypeName);

            bool condition2 = true;
            if (StatusName != "全部") condition2 = m.StatusName == StatusName;

            bool condition3 = true;
            if (CreateTimeStart.HasValue)
                condition3 = m.CreateTime >= Convert.ToDateTime(CreateTimeStart.Value.ToString("yyyy-MM-dd") + " 00:00:00");
           
            bool condition4 = true;
            if (CreateTimeEnd.HasValue)
                condition4 = m.CreateTime <= Convert.ToDateTime(CreateTimeEnd.Value.ToString("yyyy-MM-dd") + " 23:59:59");

            return condition1 && condition2 && condition3 && condition4;
        }

        public RelayCommand<object> AddEditCommand
        {
            get
            {
                return new RelayCommand<object>((obj) =>
                {
                    bool success = int.TryParse(obj.ToString(), out int editId);
                    if (!success) return;

                    Type type = Type.GetType("SmartWeekly.Views.Pages.TodoTypePages.TodoTypeAddEdit");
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

                    var m = context.TodoTypes.Find(editId);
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
                        count = SelectedItems.AsQueryable().Cast<TodoTypeDTO>().Where(u => u.Status != 1).Count();

                    if (count == 0)
                    {
                        HandyControl.Controls.MessageBox.Show("请选择要批量删除的数据！\n并且已经删除过的不必删除！", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    MessageBoxResult mbr = HandyControl.Controls.MessageBox.Show("你确实要删除选中的数据吗？", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question);
                    if (mbr != MessageBoxResult.Yes) return;

                    foreach (TodoTypeDTO item in SelectedItems)
                    {
                        if (item.Status == 1) continue;
                        var m = context.TodoTypes.Find(item.TodoTypeId);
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
                    dialog.FileName = "任务类型列表.xlsx";
                    if (dialog.ShowDialog() == true)
                    {
                        try
                        {
                            DataTable dt = DataTableToListHelper<TodoTypeDTO>.ListToDataTable(Models);
                            dt.Columns["TodoTypeId"].ColumnName = "任务类型编号";
                            dt.Columns["TodoTypeName"].ColumnName = "任务类型名称";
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
    }
}
