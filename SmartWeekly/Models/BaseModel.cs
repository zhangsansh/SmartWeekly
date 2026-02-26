using CommunityToolkit.Mvvm.ComponentModel;
using SmartWeekly.Helpers;
using System;
using System.ComponentModel.DataAnnotations;

namespace SmartWeekly.Models
{
    /// <summary>
    /// 所有实体模型的基类
    /// </summary>
    public class BaseModel : ObservableObject
    {
        private int status = 0;
        /// <summary>
        /// 数据状态（0正常，1删除）
        /// </summary>
        [Required]
        public int Status
        {
            get => status;
            set => SetProperty(ref status, value);
        }

        private int createUserId = LoginInfo.CurrentUser == null ? 0 : LoginInfo.CurrentUser.UserId;
        /// <summary>
        /// 创建人
        /// </summary>
        [Required]
        public int CreateUserId
        {
            get => createUserId;
            set => SetProperty(ref createUserId, value);
        }

        private DateTime createTime = DateTime.Now;
        /// <summary>
        /// 创建时间
        /// </summary>
        [Required]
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
