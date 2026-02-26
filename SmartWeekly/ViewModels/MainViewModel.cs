using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SmartWeekly.Helpers;
using SmartWeekly.Models;
using System;
using System.Collections.Generic;
using System.Timers;
using System.Windows.Controls;

namespace SmartWeekly.ViewModels
{
    public class MainViewModel : ObservableObject
    {
        Timer timer = new Timer(1000);
        public MainViewModel()
        {
            timer.Elapsed += Timer_Elapsed;
            timer.Start();
        }

        private void Timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            WindowTitle = $"智能周报SmartWeekly {DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")} {DateTime.Now.ToString("dddd")}";
        }

        private User currentUser = LoginInfo.CurrentUser;
        public User CurrentUser
        {
            get => currentUser;
            set => SetProperty(ref currentUser, value);
        }

        private string windowTitle = $"智能周报SmartWeekly {DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")} {DateTime.Now.ToString("dddd")}";
        public string WindowTitle
        {
            get => windowTitle;
            set => SetProperty(ref windowTitle, value);
        }

        private int slideWidth = 260;
        public int SlideWidth
        {
            get => slideWidth;
            set => SetProperty(ref slideWidth, value);
        }

        private UserControl page;
        public UserControl Page
        {
            get => page;
            set => SetProperty(ref page, value);
        }

        private string collapsedIcon = char.ConvertFromUtf32(0xe692);
        public string CollapsedIcon
        {
            get => collapsedIcon;
            set => SetProperty(ref collapsedIcon, value);
        }

        private List<Item> expandableItems = new List<Item>() {
            new Item(){
                Icon=char.ConvertFromUtf32(0xe673),
                Header="管理工作台",
                PagePath="Worktop",
                IsExpanded=false,
                Content=null
            },
            new Item(){
                Icon=char.ConvertFromUtf32(0xe686),
                Header="个人工作台",
                PagePath="PersonalWorktop",
                IsExpanded=false,
                Content=null
            },
            new Item(){
                Icon=char.ConvertFromUtf32(0xe683),
                Header="基础数据",
                PagePath="UserPages.UserList",
                IsExpanded=false,
                Content=new List<SubItem>(){
                    new SubItem(){
                        Icon=char.ConvertFromUtf32(0xe694),
                        PagePath="UserPages.UserList",
                        Header="用户管理"
                    },
                    new SubItem(){
                        Icon=char.ConvertFromUtf32(0xe688),
                        PagePath="TodoTypePages.TodoTypeList",
                        Header="任务类型管理"
                    }
                }
            },
            new Item(){
                Icon=char.ConvertFromUtf32(0xe687),
                Header="任务管理",
                PagePath="TodoPages.TodoList",
                IsExpanded=false,
                Content=new List<SubItem>(){
                     new SubItem(){
                         Icon=char.ConvertFromUtf32(0xe68f),
                         PagePath="TodoPages.TodoList",
                         Header="任务下达"
                     },
                     new SubItem(){
                         Icon=char.ConvertFromUtf32(0xe677),
                         PagePath="FeedbackPages.FeedbackList",
                         Header="进度反馈"
                     },
                     new SubItem(){
                         Icon=char.ConvertFromUtf32(0xe671),
                         PagePath="AcceptPages.AcceptList",
                         Header="任务验收"
                     },
                     new SubItem(){
                         Icon=char.ConvertFromUtf32(0xe691),
                         PagePath="HastenPages.HastenList",
                         Header="催办记录"
                     },
                     new SubItem(){
                         Icon=char.ConvertFromUtf32(0xe695),
                         PagePath="HandoverPages.HandoverList",
                         Header="任务转交"
                     },
                     new SubItem(){
                         Icon=char.ConvertFromUtf32(0xe67b),
                         PagePath="DelayPages.DelayList",
                         Header="延期申请"
                     },
                }
            }
        };
        public List<Item> ExpandableItems
        {
            get => expandableItems;
            set => SetProperty(ref expandableItems, value);
        }

        public RelayCommand UnloadedCommand
        {
            get
            {
                return new RelayCommand(() =>
                {
                    timer.Stop();
                    App.Current.Shutdown();
                });
            }
        }
        public RelayCommand<string> OpenCommand
        {
            get
            {
                return new RelayCommand<string>((pagePath) =>
                {
                    pagePath = $"SmartWeekly.Views.Pages.{pagePath}";
                    Page = Activator.CreateInstance(Type.GetType(pagePath)) as UserControl;
                });
            }
        }
        public RelayCommand ToggleCommand
        {
            get
            {
                return new RelayCommand(() =>
                {
                    SlideWidth = SlideWidth == 260 ? 40 : 260;
                    CollapsedIcon = SlideWidth == 260 ? char.ConvertFromUtf32(0xe692) : char.ConvertFromUtf32(0xe693);
                });
            }
        }

        public RelayCommand LogoutCommand
        {
            get
            {
                return new RelayCommand(() =>
                {
                    App.Current.Shutdown();
                    System.Diagnostics.Process.Start(App.ResourceAssembly.Location);
                });
            }
        }

    }


    public class Item
    {
        /// <summary>
        /// 图标，使用阿里图标库
        /// </summary>
        public string Icon { get; set; }
        /// <summary>
        /// 标题文本
        /// </summary>
        public object Header { get; set; }
        /// <summary>
        /// 点击跳转的页面路径
        /// </summary>
        public string PagePath { get; set; }
        /// <summary>
        /// 如果有子项，默认是否展开
        /// </summary>
        public bool IsExpanded { get; set; }
        /// <summary>
        /// 子项列表
        /// </summary>
        public List<SubItem> Content { get; set; }
    }

    public class SubItem
    {
        /// <summary>
        /// 图标，使用阿里图标库
        /// </summary>
        public string Icon { get; set; }
        /// <summary>
        /// 标题文本
        /// </summary>
        public string Header { get; set; }
        /// <summary>
        /// 点击跳转的页面路径
        /// </summary>
        public string PagePath { get; set; }
    }
}
