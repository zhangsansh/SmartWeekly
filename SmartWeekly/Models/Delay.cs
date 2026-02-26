using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartWeekly.Models
{
    /// <summary>
    /// 任务延期申请表
    /// </summary>
    [Table("Delay")]
    public class Delay : BaseModel
    {
        private int delayId;
        /// <summary>
        /// 任务延期申请Id
        /// </summary>
        [Key]
        public int DelayId
        {
            get => delayId;
            set => SetProperty(ref delayId, value);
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

        private DateTime delayTime;
        /// <summary>
        /// 延期时间
        /// </summary>
        [Required]
        public DateTime DelayTime
        {
            get => delayTime;
            set => SetProperty(ref delayTime, value);
        }

        private string reason;
        /// <summary>
        /// 延期原因
        /// </summary>
        [Required]
        [Column(TypeName = "text")]
        public string Reason
        {
            get => reason;
            set => SetProperty(ref reason, value);
        }
    }
}
