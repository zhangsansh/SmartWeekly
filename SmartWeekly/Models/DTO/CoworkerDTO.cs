namespace SmartWeekly.Models.DTO
{
    public class CoworkerDTO : BaseDTO
    {
        private int id;
        /// <summary>
        /// Id
        /// </summary>
        public int Id
        {
            get => id;
            set => SetProperty(ref id, value);
        }

        private int todoId;
        /// <summary>
        /// 任务类型Id
        /// </summary>
        public int TodoId
        {
            get => todoId;
            set => SetProperty(ref todoId, value);
        }

        private int coworkerId;
        /// <summary>
        /// 任务协作人Id
        /// </summary>
        public int CoworkerId
        {
            get => coworkerId;
            set => SetProperty(ref coworkerId, value);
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

        private string coworkerName;
        /// <summary>
        /// 任务协作人名称
        /// </summary>
        public string CoworkerName
        {
            get => coworkerName;
            set => SetProperty(ref coworkerName, value);
        }
        #endregion
    }
}
