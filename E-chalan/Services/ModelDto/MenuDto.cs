namespace E_chalan.Services.ModelDto
{
    public class MenuDto
    {
        public int MenuId { get; set; }
        public string MenuName { get; set; }
        public string Href { get; set; }
        public string Icon { get; set; }
        public int? ParentId { get; set; }
        public List<MenuDto> Children { get; set; } = new List<MenuDto>();
    }
    public class RoleDto
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; }
    }
}
