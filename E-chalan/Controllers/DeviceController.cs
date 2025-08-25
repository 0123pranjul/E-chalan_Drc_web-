using E_chalan.Models;
using E_chalan.Services.Interfaces;
using E_chalan.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Net.Http;

namespace E_chalan.Controllers
{
    public class DeviceController : Controller
    {
        private readonly PoliceChallanDrcContext _context;
        private readonly IMessageService message;
        private readonly string _endpoint = "api/TblZoneMasters";
        private readonly string _endpointHead = "api/TblHeadquarters";
        private readonly IApiService _apiService;
        private readonly IOptions<ApiSettings> _apiSettings;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public DeviceController(PoliceChallanDrcContext context, IMessageService message, IApiService apiService, IOptions<ApiSettings> apiSettings, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            this.message = message;
            _apiService = apiService;
            _apiSettings = apiSettings;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<IActionResult> Index()
        {
            var endpoint = "api/Device/Get_device_information";
            var result = await _apiService.GetReturnDataAsync<List<tbl_device_information>>(endpoint);

            if (result != null && result.IsSuccess)
            {
                return View(result.Data);
            }

            ViewBag.ErrorMessage = result?.Mesg ?? "Error fetching device information.";
            return View(new List<tbl_device_information>());
        }

     
    
    }
}
