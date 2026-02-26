namespace SmartWeekly.Models.DTO
{
    public class TodoTypeDTO : BaseDTO
    {
        private int todoTypeId;
        /// <summary>
        /// 任务类型Id
        /// </summary>
        public int TodoTypeId
        {
            get => todoTypeId;
            set => SetProperty(ref todoTypeId, value);
        }

        private string todoTypeName;
        /// <summary>
        /// 任务类型名称
        /// </summary>
        public string TodoTypeName
        {
            get => todoTypeName;
            set => SetProperty(ref todoTypeName, value);
        }
    }
}
