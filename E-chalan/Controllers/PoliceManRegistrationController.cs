using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using E_chalan.Models;
using E_chalan.Services.Interfaces;
using E_chalan.Services;
using Microsoft.Extensions.Options;

namespace E_chalan.Controllers
{
    public class PoliceManRegistrationController : Controller
    {
        private readonly PoliceChallanDrcContext _context;
        private readonly IMessageService message;
        private readonly string _endpoint = "api/TblPoliceRegistrations";
        private readonly string _endpointHead = "api/TblHeadquarters";
        private readonly IApiService _apiService;
        private readonly IOptions<ApiSettings> _apiSettings;


        public PoliceManRegistrationController(PoliceChallanDrcContext context, IMessageService message, IApiService apiService, IOptions<ApiSettings> apiSettings)
        {
            _context = context;
            this.message = message;
            _apiService = apiService;
            _apiSettings = apiSettings;
        }
        public async Task<IActionResult> Index()
        {
            try
            {
                var zones = await _apiService.GetAllAsync<TblPoliceRegistration>(_endpoint + "/GetTblPoliceRegistrations");
                message.Success("All Police Details !!!");
                return View(zones);
            }
            catch (Exception ex)
            {
                message.Error($"{ex} , Something went wrong while loading Police.");
                return View(new List<TblPoliceRegistration>());
            }
        }

        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var zone = await _apiService.GetByIdAsync<TblPoliceRegistration>(_endpoint + "/GetTblPoliceRegistration", id);
                message.Success("Police Details !!!");
                return View(zone);
            }
            catch (Exception ex)
            {
                message.Error($"{ex} , Something went wrong while loading police.");
                return View(new List<TblPoliceRegistration>());
            }
        }

        public IActionResult Create()
        {
            ViewBag.ApiBaseUrl = _apiSettings.Value.BaseUrl;
            return View();
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PoliceId,Username,Password,Name,MobileNo,EmailId,Address,PoliceStationId,IsActive,CreatedBy,CreatedDate,UpdatedBy,UpdatedDate,Token,DeviceId")] TblPoliceRegistration tblPoliceRegistration)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var result = await _apiService.PostAsync<TblPoliceRegistration, ApiResponse>(_endpoint + "/PostTblPoliceRegistration", tblPoliceRegistration);
                    if (result.Success)
                    {
                        message.Success($"{result.Message} !!!");
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        message.Error($"{result.Message} !!!");
                    }
                }
                catch (Exception ex)
                {
                    message.Error($"{ex} , Something went wrong while loading police .");
                    return View(new List<TblPoliceRegistration>());
                }
            }

            return View(tblPoliceRegistration);
        }

       
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var zone = await _apiService.GetByIdAsync<TblPoliceRegistration>(_endpoint + "/GetTblPoliceRegistration", id);
                ViewBag.ApiBaseUrl = _apiSettings.Value.BaseUrl;
                message.Success("Police Details !!!");
                return View(zone);
            }
            catch (Exception ex)
            {
                message.Error($"{ex} , Something went wrong while loading police.");
                return View(new List<TblPoliceRegistration>());
            }
        }

     
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PoliceId,Username,Password,Name,MobileNo,EmailId,Address,PoliceStationId,IsActive,CreatedBy,CreatedDate,UpdatedBy,UpdatedDate,Token,DeviceId")] TblPoliceRegistration tblPoliceRegistration)
        {
            if (!ModelState.IsValid)
            {
                return View(tblPoliceRegistration);
            }
            try
            {
                bool result = await _apiService.UpdateAsync(_endpoint + "/PutTblPoliceRegistration", id, tblPoliceRegistration);
                if (result)
                {
                    message.Success("police Details !!!");
                    return RedirectToAction("Index");
                }
                else
                {
                    message.Error("Failed to update Police via API.");
                    return View(tblPoliceRegistration);
                }
            }
            catch (Exception ex)
            {
                message.Error($"{ex} , Something went wrong while loading police.");
                return View(new List<TblZoneMaster>());
            }
        }

        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var zone = await _apiService.GetByIdAsync<TblPoliceRegistration>(_endpoint + "/GetTblPoliceRegistration", id);
                ViewBag.ApiBaseUrl = _apiSettings.Value.BaseUrl;
                message.Success("Police Details !!!");
                return View(zone);
            }
            catch (Exception ex)
            {
                message.Error($"{ex} , Something went wrong while loading police.");
                return View(new List<TblPoliceRegistration>());
            }
        }

      
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tblZoneMaster = await _context.TblPoliceRegistrations.FindAsync(id);
            if (tblZoneMaster == null)
            {
                return NotFound();
            }
            try
            {
                var result = await _apiService.PostAsync<TblPoliceRegistration, ApiResponse>(_endpoint + "/DeleteTblPoliceRegistration", tblZoneMaster);
                if (result.Success)
                {
                    message.Success($"{result.Message} !!!");
                    return RedirectToAction("Index");
                }
                else
                {
                    message.Error($"{result.Message} !!!");
                }

            }
            catch (HttpRequestException ex)
            {
                message.Error($"{ex} , Something went wrong while loading police.");
                return View(new List<TblPoliceRegistration>());
            }

            return RedirectToAction(nameof(Index));
        }

        private bool TblPoliceRegistrationExists(int id)
        {
          return (_context.TblPoliceRegistrations?.Any(e => e.PoliceId == id)).GetValueOrDefault();
        }
    }
}
