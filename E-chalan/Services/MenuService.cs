using E_chalan.Services.Interfaces;
using E_chalan.Services.ModelDto;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace E_chalan.ViewComponents
{
    public class MenuViewComponent : ViewComponent
    {
        private readonly IApiService _apiService;
        private readonly string _endpoint = "api/Basic";

        public MenuViewComponent(IApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            int roleId = HttpContext.Session.GetInt32("RoleId") ?? 0;
            // You can later fetch from claims
          //  int roleId = 1; // example value

            // Call your actual endpoint returning list of menu for that role
            var menuList = await _apiService.GetAllAsync<MenuDto>($"{_endpoint}/GetMenusByRoleID?id={roleId}");
            var menuTree = menuList
                .Where(m => m.ParentId == null)
                .Select(parent => {
                    parent.Children = menuList.Where(child => child.ParentId == parent.MenuId).ToList();
                    return parent;
                }).ToList();

            return View(menuTree);
        }
    }
}
