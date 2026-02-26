using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartWeekly.Models
{
    /// <summary>
    /// 任务计划表
    /// </summary>
    [Table("Todo")]
    public class Todo : BaseModel
    {
        private int todoId;
        /// <summary>
        /// 任务Id
        /// </summary>
        [Key]
        public int TodoId
        {
            get => todoId;
            set => SetProperty(ref todoId, value);
        }

        private string todoName;
        /// <summary>
        /// 任务名称
        /// </summary>
        [Required]
        [Column(TypeName = "varchar")]
        [StringLength(30)]
        public string TodoName
        {
            get => todoName;
            set => SetProperty(ref todoName, value);
        }

        private int todoTypeId;
        /// <summary>
        /// 任务类型Id
        /// </summary>
        [Required]
        public int TodoTypeId
        {
            get => todoTypeId;
            set => SetProperty(ref todoTypeId, value);
        }

        private int leaderId;
        /// <summary>
        /// 任务负责人Id
        /// </summary>
        [Required]
        public int LeaderId
        {
            get => leaderId;
            set => SetProperty(ref leaderId, value);
        }

        private int acceptId;
        /// <summary>
        /// 任务验收人Id
        /// </summary>
        [Required]
        public int AcceptId
        {
            get => acceptId;
            set => SetProperty(ref acceptId, value);
        }

        private int priority;
        /// <summary>
        /// 任务优先级（0低，1中，2高）
        /// </summary>
        [Required]
        public int Priority
        {
            get => priority;
            set => SetProperty(ref priority, value);
        }

        private DateTime startTime;
        /// <summary>
        /// 开始时间
        /// </summary>
        [Required]
        public DateTime StartTime
        {
            get => startTime;
            set => SetProperty(ref startTime, value);
        }

        private DateTime endTime;
        /// <summary>
        /// 结束时间
        /// </summary>
        [Required]
        public DateTime EndTime
        {
            get => endTime;
            set => SetProperty(ref endTime, value);
        }

        private int todoStatus;
        /// <summary>
        /// 任务状态（0未开始，1正常进行中，2正常完成，3超期完成，4超期未完成）
        /// </summary>
        [Required]
        public int TodoStatus
        {
            get => todoStatus;
            set => SetProperty(ref todoStatus, value);
        }

        private byte[] attachment;
        /// <summary>
        /// 附件（要求：只能是.txt或.doc或.docx）
        /// </summary>
        public byte[] Attachment
        {
            get => attachment;
            set => SetProperty(ref attachment, value);
        }

        private byte[] image;
        /// <summary>
        /// 图片（要求：.png或.jpg或.jpeg）
        /// </summary>
        public byte[] Image
        {
            get => image;
            set => SetProperty(ref image, value);
        }

        private string todoDetail;
        /// <summary>
        /// 任务详情
        /// </summary>
        [Column(TypeName = "text")]
        public string TodoDetail
        {
            get => todoDetail;
            set => SetProperty(ref todoDetail, value);
        }

        private string plan;
        /// <summary>
        /// 任务执行计划
        /// </summary>
        [Required]
        [Column(TypeName = "text")]
        public string Plan
        {
            get => plan;
            set => SetProperty(ref plan, value);
        }
    }
}
