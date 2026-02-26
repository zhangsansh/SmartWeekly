using System;

namespace SmartWeekly.Models.DTO
{
    public class DelayDTO : BaseDTO
    {
        private int delayId;
        /// <summary>
        /// 任务延期申请Id
        /// </summary>
        public int DelayId
        {
            get => delayId;
            set => SetProperty(ref delayId, value);
        }

        private int todoId;
        /// <summary>
        /// 任务Id
        /// </summary>
        public int TodoId
        {
            get => todoId;
            set => SetProperty(ref todoId, value);
        }

        private DateTime delayTime;
        /// <summary>
        /// 延期时间
        /// </summary>
        public DateTime DelayTime
        {
            get => delayTime;
            set => SetProperty(ref delayTime, value);
        }

        private string reason;
        /// <summary>
        /// 延期原因
        /// </summary>
        public string Reason
        {
            get => reason;
            set => SetProperty(ref reason, value);
        }

        #region 扩展的属性
        private string todoName;
        /// <summary>
        /// 任务名称
        /// </summary>
        public string TodoName
        {
            get => todoName;
            set => SetProperty(ref todoName, value);
        }
        #endregion
    }
}
