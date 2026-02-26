using Microsoft.Extensions.DependencyInjection;
using SmartWeekly.DBContext;
using SmartWeekly.Models;
using SmartWeekly.Models.DTO;
using SmartWeekly.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SmartWeekly.Helpers
{
    public static class DataDictionaryHelper
    {
        private static SmartWeeklyContext context = App.Current.Services.GetService<SmartWeeklyContext>();
        public static List<TodoType> GetTodoType()
        {
            List<TodoType> list = context.TodoTypes.Where(t => t.Status == 0).ToList();
            list.Insert(0, new TodoType() { TodoTypeId = -1, TodoTypeName = "全部" });
            return list;
        }

        public static List<Todo> GetTodo()
        {
            List<Todo> list = context.Todos.Where(t => t.Status == 0).ToList();
            list.Insert(0, new Todo() { TodoId = -1, TodoName = "全部" });
            return list;
        }

        public static string GetTodoTypeName(int todoTypeId)
        {
            TodoType todoType = context.TodoTypes.Find(todoTypeId);
            return todoType.TodoTypeName;
        }

        public static int GetTodoTypeId(string todoTypeName)
        {
            TodoType todoType = context.TodoTypes.Single(t => t.TodoTypeName == todoTypeName);
            return todoType.TodoTypeId;
        }

        public static string GetPriorityName(int priority)
        {
            string result = "全部";
            if (priority == 0)
            {
                result = "低";
            }
            else if (priority == 1)
            {
                result = "中";
            }
            else if (priority == 2)
            {
                result = "高";
            }
            return result;
        }

        public static int GetPriority(string priorityName)
        {
            int result = -1;
            if (priorityName == "低")
            {
                result = 0;
            }
            else if (priorityName == "中")
            {
                result = 1;
            }
            else if (priorityName == "高")
            {
                result = 2;
            }
            return result;
        }

        public static string GetTodoStatusName(int todoStatus)
        {
            string result = "全部";
            if (todoStatus == 0)
            {
                result = "未开始";
            }
            else if (todoStatus == 1)
            {
                result = "正常进行中";
            }
            else if (todoStatus == 2)
            {
                result = "正常完成";
            }
            else if (todoStatus == 3)
            {
                result = "超期完成";
            }
            else if (todoStatus == 4)
            {
                result = "超期未完成";
            }
            return result;
        }

        public static int GetTodoStatus(string todoStatusName)
        {
            int result = -1;
            if (todoStatusName == "未开始")
            {
                result = 0;
            }
            else if (todoStatusName == "正常进行中")
            {
                result = 1;
            }
            else if (todoStatusName == "正常完成")
            {
                result = 2;
            }
            else if (todoStatusName == "超期完成")
            {
                result = 3;
            }
            else if (todoStatusName == "超期未完成")
            {
                result = 4;
            }
            return result;
        }

        public static UserDTO GetUserDTO(int userId)
        {
            var query = from item1 in context.Users
                        select new UserDTO
                        {
                            UserId = item1.UserId,
                            UserName = item1.UserName,
                        };

            return query.Single(u => u.UserId == userId);
        }

        public static List<UserDTO> GetListUserDTO(int todoId)
        {
            var query = from item1 in context.Coworkers
                        join item2 in context.Users on item1.CoworkerId equals item2.UserId
                        where item1.TodoId == todoId
                        select new UserDTO
                        {
                            UserId = item1.CoworkerId,
                            UserName = item2.UserName
                        };

            return query.ToList();
        }
    }
}
