namespace SmartWeekly.Models.DTO
{
    public class UserDTO : BaseDTO
    {
        private int userId;
        /// <summary>
        /// 用户Id
        /// </summary>
        public int UserId
        {
            get => userId;
            set => SetProperty(ref userId, value);
        }

        private string userName;
        /// <summary>
        /// 用户名
        /// </summary>
        public string UserName
        {
            get => userName;
            set => SetProperty(ref userName, value);
        }

        private string password;
        /// <summary>
        /// 用户密码
        /// </summary>
        public string Password
        {
            get => password;
            set => SetProperty(ref password, value);
        }
    }
}
