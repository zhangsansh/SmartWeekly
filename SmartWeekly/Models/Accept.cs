using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartWeekly.Models
{
    /// <summary>
    /// 任务验收表
    /// </summary>
    [Table("Accept")]
    public class Accept : BaseModel
    {
        private int acceptId;
        /// <summary>
        /// 任务验收Id
        /// </summary>
        [Key]
        public int AcceptId
        {
            get => acceptId;
            set => SetProperty(ref acceptId, value);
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

        private DateTime finishTime;
        /// <summary>
        /// 完成时间
        /// </summary>
        [Required]
        public DateTime FinishTime
        {
            get => finishTime;
            set => SetProperty(ref finishTime, value);
        }

        private string finishDetail;
        /// <summary>
        /// 任务完成详情
        /// </summary>
        [Required]
        [Column(TypeName = "text")]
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
    }
}
