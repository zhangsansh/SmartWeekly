using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartWeekly.Models
{
    /// <summary>
    /// 用户表
    /// </summary>
    [Table("User")]
    public class User : BaseModel
    {
        private int userId;
        /// <summary>
        /// 用户Id
        /// </summary>
        [Key]
        public int UserId
        {
            get => userId;
            set => SetProperty(ref userId, value);
        }

        private string userName;
        /// <summary>
        /// 用户名
        /// </summary>
        [Required]
        [Column(TypeName = "varchar")]
        [StringLength(20)]
        public string UserName
        {
            get => userName;
            set => SetProperty(ref userName, value);
        }

        private string password;
        /// <summary>
        /// 用户密码
        /// </summary>
        [Required]
        [Column(TypeName = "varchar")]
        [StringLength(40)]
        public string Password
        {
            get => password;
            set => SetProperty(ref password, value);
        }
    }
}
