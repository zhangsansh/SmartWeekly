namespace SmartWeekly.Models.DTO
{
    public class HandoverDTO : BaseDTO
    {
        private int handoverId;
        /// <summary>
        /// 任务转交Id
        /// </summary>
        public int HandoverId
        {
            get => handoverId;
            set => SetProperty(ref handoverId, value);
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

        private int newLeaderId;
        /// <summary>
        /// 任务新负责Id
        /// </summary>
        public int NewLeaderId
        {
            get => newLeaderId;
            set => SetProperty(ref newLeaderId, value);
        }

        private string remark;
        /// <summary>
        /// 备注
        /// </summary>
        public string Remark
        {
            get => remark;
            set => SetProperty(ref remark, value);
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

        private string newLeaderName;
        /// <summary>
        /// 任务新负责名称
        /// </summary>
        public string NewLeaderName
        {
            get => newLeaderName;
            set => SetProperty(ref newLeaderName, value);
        }
        #endregion
    }
}
