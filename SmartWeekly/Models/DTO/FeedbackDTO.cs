namespace SmartWeekly.Models.DTO
{
    public class FeedbackDTO : BaseDTO
    {
        private int feedbackId;
        /// <summary>
        /// 任务反馈Id
        /// </summary>
        public int FeedbackId
        {
            get => feedbackId;
            set => SetProperty(ref feedbackId, value);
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

        private int feedbackStatus;
        /// <summary>
        /// 反馈状态（0正常进行，1进度风险，2任务完成）
        /// </summary>
        public int FeedbackStatus
        {
            get => feedbackStatus;
            set => SetProperty(ref feedbackStatus, value);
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

        private byte[] feedbackAttachment;
        /// <summary>
        /// 反馈附件（要求：只能是.txt或.doc或.docx）
        /// </summary>
        public byte[] FeedbackAttachment
        {
            get => feedbackAttachment;
            set => SetProperty(ref feedbackAttachment, value);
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

        private string feedbackStatusName;
        /// <summary>
        /// 反馈状态名称（0正常进行，1进度风险，2任务完成）
        /// </summary>
        public string FeedbackStatusName
        {
            get => feedbackStatusName;
            set => SetProperty(ref feedbackStatusName, value);
        }
        #endregion
    }
}
