namespace E_chalan.Services.ViewModel
{
    public class UserRoleMappingViewModel
    {
        public int RoleId { get; set; }
        public List<int> SelectedUserIds { get; set; } = new List<int>();
        public int? ParentId { get; set; }
    }
}
