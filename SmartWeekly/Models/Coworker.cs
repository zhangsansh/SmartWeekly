using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartWeekly.Models
{
    /// <summary>
    /// 任务协作人表
    /// </summary>
    [Table("Coworker")]
    public class Coworker : BaseModel
    {
        private int id;
        /// <summary>
        /// Id
        /// </summary>
        [Key]
        public int Id
        {
            get => id;
            set => SetProperty(ref id, value);
        }

        private int todoId;
        /// <summary>
        /// 任务类型Id
        /// </summary>
        [Required]
        public int TodoId
        {
            get => todoId;
            set => SetProperty(ref todoId, value);
        }

        private int coworkerId;
        /// <summary>
        /// 任务协作人Id
        /// </summary>
        [Required]
        public int CoworkerId
        {
            get => coworkerId;
            set => SetProperty(ref coworkerId, value);
        }
    }
}
