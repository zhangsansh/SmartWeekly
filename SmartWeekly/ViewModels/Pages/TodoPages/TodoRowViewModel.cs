using CommunityToolkit.Mvvm.ComponentModel;
using SmartWeekly.Models.DTO;

namespace SmartWeekly.ViewModels.Pages.TodoPages
{
    // 是给每行的任务添加一个是否弹出的标识 
    public class TodoRowViewModel : ObservableObject
    {
        public TodoDTO Todo { get; }

        // 弹出的标识 ，false隐藏，true打开
        private bool isPopupOpen;
        public bool IsPopupOpen
        {
            get => isPopupOpen;
            set => SetProperty(ref isPopupOpen, value);
        }

        public TodoRowViewModel(TodoDTO dto)
        {
            Todo = dto;
        }
    }
}
