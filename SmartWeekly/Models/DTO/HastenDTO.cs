namespace SmartWeekly.Models.DTO
{
    public class HastenDTO : BaseDTO
    {
        private int hastenId;
        /// <summary>
        /// 任务催办记录Id
        /// </summary>
        public int HastenId
        {
            get => hastenId;
            set => SetProperty(ref hastenId, value);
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
        #endregion
    }
}
