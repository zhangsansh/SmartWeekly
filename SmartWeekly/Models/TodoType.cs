using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartWeekly.Models
{
    /// <summary>
    /// 任务类型表
    /// </summary>
    [Table("TodoType")]
    public class TodoType : BaseModel
    {
        private int todoTypeId;
        /// <summary>
        /// 任务类型Id
        /// </summary>
        [Key]
        public int TodoTypeId
        {
            get => todoTypeId;
            set => SetProperty(ref todoTypeId, value);
        }

        private string todoTypeName;
        /// <summary>
        /// 任务类型名称
        /// </summary>
        [Required]
        [Column(TypeName = "varchar")]
        [StringLength(20)]
        public string TodoTypeName
        {
            get => todoTypeName;
            set => SetProperty(ref todoTypeName, value);
        }
    }
}
