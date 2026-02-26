using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartWeekly.Models
{
    /// <summary>
    /// 任务转交表
    /// </summary>
    [Table("Handover")]
    public class Handover : BaseModel
    {
        private int handoverId;
        /// <summary>
        /// 任务转交Id
        /// </summary>
        [Key]
        public int HandoverId
        {
            get => handoverId;
            set => SetProperty(ref handoverId, value);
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

        private int newLeaderId;
        /// <summary>
        /// 任务新负责Id
        /// </summary>
        [Required]
        public int NewLeaderId
        {
            get => newLeaderId;
            set => SetProperty(ref newLeaderId, value);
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
    }
}
