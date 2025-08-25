using Microsoft.AspNetCore.Mvc.Rendering;

namespace E_chalan.Services.ViewModel
{
    public class AssignMenuPermissionViewModel
    {
        public string SelectedRole { get; set; }
        public List<SelectListItem> Roles { get; set; }
        public List<MenuPermissionDto> MenuPermissions { get; set; }
    }
    public class MenuPermissionDto
    {
        //    public int MenuId { get; set; }
        //    public string MenuName { get; set; }
        //    public bool CanRead { get; set; }
        //    public bool CanWrite { get; set; }
        ////    public bool CanUpdate { get; set; }
        //    public bool CanDelete { get; set; }
        //    public int? ParentId { get; set; }
        //    public List<MenuPermissionDto> Children { get; set; } = new List<MenuPermissionDto>();
        public int MenuId { get; set; }
        public string MenuName { get; set; }
        public bool CanRead { get; set; }
        public bool CanWrite { get; set; }
        public bool CanDelete { get; set; }
        public int? ParentId { get; set; }
        public int? Level { get; set; } // optional: used for indentation
        public List<MenuPermissionDto> Children { get; set; } = new();
    }

}
