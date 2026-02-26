using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartWeekly.Models
{
    /// <summary>
    /// 任务反馈表
    /// </summary>
    [Table("Feedback")]
    public class Feedback : BaseModel
    {
        private int feedbackId;
        /// <summary>
        /// 任务反馈Id
        /// </summary>
        [Key]
        public int FeedbackId
        {
            get => feedbackId;
            set => SetProperty(ref feedbackId, value);
        }

        private int todoId;
        /// <summary>
        /// 任务Id
        /// </summary>
        [Required]
        public int TodoId
        {
            get => todoId;
            set => SetProperty(ref todoId, value);
        }

        private int feedbackStatus;
        /// <summary>
        /// 反馈状态（0正常进行，1进度风险，2任务完成）
        /// </summary>
        [Required]
        public int FeedbackStatus
        {
            get => feedbackStatus;
            set => SetProperty(ref feedbackStatus, value);
        }

        private string remark;
        /// <summary>
        /// 备注
        /// </summary>
        [Column(TypeName = "text")]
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
    }
}
