using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartWeekly.Models
{
    /// <summary>
    /// 任务催办记录表
    /// </summary>
    [Table("Hasten")]
    public class Hasten : BaseModel
    {
        private int hastenId;
        /// <summary>
        /// 任务催办记录Id
        /// </summary>
        [Key]
        public int HastenId
        {
            get => hastenId;
            set => SetProperty(ref hastenId, value);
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
