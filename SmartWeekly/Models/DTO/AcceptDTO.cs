using System;

namespace SmartWeekly.Models.DTO
{
    public class AcceptDTO : BaseDTO
    {
        private int acceptId;
        /// <summary>
        /// 任务验收Id
        /// </summary>
        public int AcceptId
        {
            get => acceptId;
            set => SetProperty(ref acceptId, value);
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

        private DateTime finishTime;
        /// <summary>
        /// 完成时间
        /// </summary>
        public DateTime FinishTime
        {
            get => finishTime;
            set => SetProperty(ref finishTime, value);
        }

        private string finishDetail;
        /// <summary>
        /// 任务完成详情
        /// </summary>
        public string FinishDetail
        {
            get => finishDetail;
            set => SetProperty(ref finishDetail, value);
        }

        private byte[] acceptAttachment;
        /// <summary>
        /// 任务验收附件（要求：只能是.txt或.doc或.docx）
        /// </summary>
        public byte[] AcceptAttachment
        {
            get => acceptAttachment;
            set => SetProperty(ref acceptAttachment, value);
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
