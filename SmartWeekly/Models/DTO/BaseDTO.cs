using CommunityToolkit.Mvvm.ComponentModel;
using SmartWeekly.Helpers;
using System;

namespace SmartWeekly.Models.DTO
{
    public class BaseDTO : ObservableObject
    {
        private int status = 0;
        /// <summary>
        /// 数据状态（0正常，1删除）
        /// </summary>
        public int Status
        {
            get => status;
            set => SetProperty(ref status, value);
        }

        private string statusName = "正常";
        /// <summary>
        /// 数据状态名称（0正常，1删除）
        /// </summary>
        public string StatusName
        {
            get => statusName;
            set => SetProperty(ref statusName, value);
        }

        private int createUserId = LoginInfo.CurrentUser == null ? 0 : LoginInfo.CurrentUser.UserId;
        /// <summary>
        /// 创建人
        /// </summary>
        public int CreateUserId
        {
            get => createUserId;
            set => SetProperty(ref createUserId, value);
        }

        private string createUserName = LoginInfo.CurrentUser == null ? "未知" : LoginInfo.CurrentUser.UserName;
        /// <summary>
        /// 创建人名称
        /// </summary>
        public string CreateUserName
        {
            get => createUserName;
            set => SetProperty(ref createUserName, value);
        }

        private DateTime createTime = DateTime.Now;
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime
        {
            get => createTime;
            set => SetProperty(ref createTime, value);
        }

        private int? lastUpdateUserId;
        /// <summary>
        /// 最后一次修改人
        /// </summary>
        public int? LastUpdateUserId
        {
            get => lastUpdateUserId;
            set => SetProperty(ref lastUpdateUserId, value);
        }

        private string lastUpdateUserName = null;
        /// <summary>
        /// 最后一次修改人名称
        /// </summary>
        public string LastUpdateUserName
        {
            get => lastUpdateUserName;
            set => SetProperty(ref lastUpdateUserName, value);
        }

        private DateTime? lastUpdateTime;
        /// <summary>
        /// 最后一次修改时间
        /// </summary>
        public DateTime? LastUpdateTime
        {
            get => lastUpdateTime;
            set => SetProperty(ref lastUpdateTime, value);
        }
    }
}
