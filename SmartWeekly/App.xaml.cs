using Microsoft.Extensions.DependencyInjection;
using SmartWeekly.DBContext;
using SmartWeekly.ViewModels;
using SmartWeekly.ViewModels.Pages.AcceptPages;
using SmartWeekly.ViewModels.Pages.DelayPages;
using SmartWeekly.ViewModels.Pages.FeedbackPages;
using SmartWeekly.ViewModels.Pages.HandoverPages;
using SmartWeekly.ViewModels.Pages.HastenPages;
using SmartWeekly.ViewModels.Pages.TodoPages;
using SmartWeekly.ViewModels.Pages.TodoTypePages;
using SmartWeekly.ViewModels.Pages.UserPages;
using SmartWeekly.Views;
using SmartWeekly.Views.Pages.TodoPages;
using SmartWeekly.Views.Pages.UserPages;
using System;
using System.Windows;

namespace SmartWeekly
{
    /// <summary>
    /// App.xaml 的交互逻辑
    /// </summary>
    public partial class App : Application
    {
        public App()
        {
            Services = ConfigureServices();
            this.InitializeComponent();
        }

        private void Application_Startup(object sender, StartupEventArgs e)
        {
            Login loginWindow = new Login();
            if (loginWindow.ShowDialog() == true)
            {
                Main mainWindow = new Main();
                mainWindow.ShowDialog();
            }
            else
            {
                App.Current.Shutdown();
            }
        }

        /// <summary>
        /// Gets the current <see cref="App"/> instance in use
        /// </summary>
        public new static App Current => (App)Application.Current;

        /// <summary>
        /// Gets the <see cref="IServiceProvider"/> instance to resolve application services.
        /// </summary>
        public IServiceProvider Services { get; }

        /// <summary>
        /// Configures the services for the application.
        /// </summary>
        private static IServiceProvider ConfigureServices()
        {
            var services = new ServiceCollection();

            // Services
            services.AddSingleton<SmartWeeklyContext>();

            // Views
            services.AddSingleton<UserList>();
            services.AddSingleton<TodoList>();

            // ViewModels
            services.AddTransient<UserListViewModel>();
            services.AddTransient<TodoListViewModel>();
            services.AddTransient<TodoTypeListViewModel>();
            services.AddTransient<HastenListViewModel>();
            services.AddTransient<HandoverListViewModel>();
            services.AddTransient<FeedbackListViewModel>();
            services.AddTransient<DelayListViewModel>();
            services.AddTransient<AcceptListViewModel>();

            return services.BuildServiceProvider();
        }
    }
}
