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
    public class PoliceStationController : Controller
    {
        private readonly PoliceChallanDrcContext _context;
        private readonly IMessageService message;
        private readonly string _endpoint = "api/TblPoliceStationRegistrations";
        private readonly string _endpointHead = "api/TblHeadquarters";
        private readonly IApiService _apiService;
        private readonly IOptions<ApiSettings> _apiSettings;


        public PoliceStationController(PoliceChallanDrcContext context, IMessageService message, IApiService apiService, IOptions<ApiSettings> apiSettings)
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
                var zones = await _apiService.GetAllAsync<TblPoliceStationRegistration>(_endpoint + "/GetTblPoliceStationRegistrations");
                message.Success("All Police Station Details !!!");
                return View(zones);
            }
            catch (Exception ex)
            {
                message.Error($"{ex} , Something went wrong while loading Zone.");
                return View(new List<TblPoliceStationRegistration>());
            }
        }

      
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var zone = await _apiService.GetByIdAsync<TblPoliceStationRegistration>(_endpoint + "/GetTblPoliceStationRegistration", id);
                message.Success("Police Station  Details !!!");
                return View(zone);
            }
            catch (Exception ex)
            {
                message.Error($"{ex} , Something went wrong while loading police Station.");
                return View(new List<TblPoliceStationRegistration>());
            }
        }

       
        public IActionResult Create()
        {
            ViewBag.ApiBaseUrl = _apiSettings.Value.BaseUrl;
            return View();
        }

      
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PoliceStationId,StationName,Latitude,Longitude,Address,MobileNo,EmailId,ZoneId,IsActive,CreatedBy,CreatedDate,UpdatedBy,UpdatedDate")] TblPoliceStationRegistration tblPoliceStationRegistration)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var result = await _apiService.PostAsync<TblPoliceStationRegistration, ApiResponse>(_endpoint + "/PostTblPoliceStationRegistration", tblPoliceStationRegistration);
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
                    message.Error($"{ex} , Something went wrong while loading police station .");
                    return View(new List<TblPoliceStationRegistration>());
                }
            }

            return View(tblPoliceStationRegistration);
        }

       
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var zone = await _apiService.GetByIdAsync<TblPoliceStationRegistration>(_endpoint + "/GetTblPoliceStationRegistration", id);
                ViewBag.ApiBaseUrl = _apiSettings.Value.BaseUrl;
                message.Success("Police Station  Details !!!");
                return View(zone);
            }
            catch (Exception ex)
            {
                message.Error($"{ex} , Something went wrong while loading police Station.");
                return View(new List<TblPoliceStationRegistration>());
            }
        }

      
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PoliceStationId,StationName,Latitude,Longitude,Address,MobileNo,EmailId,ZoneId,IsActive,CreatedBy,CreatedDate,UpdatedBy,UpdatedDate")] TblPoliceStationRegistration tblPoliceStationRegistration)
        {
            if (!ModelState.IsValid)
            {
                return View(tblPoliceStationRegistration);
            }
            try
            {
                bool result = await _apiService.UpdateAsync(_endpoint + "/PutTblPoliceStationRegistration", id, tblPoliceStationRegistration);
                if (result)
                {
                    message.Success("police station Details !!!");
                    return RedirectToAction("Index");
                }
                else
                {
                    message.Error("Failed to update Police station via API.");
                    return View(tblPoliceStationRegistration);
                }
            }
            catch (Exception ex)
            {
                message.Error($"{ex} , Something went wrong while loading police station.");
                return View(new List<TblPoliceStationRegistration>());
            }
        }

      
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var zone = await _apiService.GetByIdAsync<TblPoliceStationRegistration>(_endpoint + "/GetTblPoliceStationRegistration", id);
                message.Success("Police Station  Details !!!");
                return View(zone);
            }
            catch (Exception ex)
            {
                message.Error($"{ex} , Something went wrong while loading police Station.");
                return View(new List<TblPoliceStationRegistration>());
            }
        }

       
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tblZoneMaster = await _context.TblPoliceStationRegistrations.FindAsync(id);
            if (tblZoneMaster == null)
            {
                return NotFound();
            }
            try
            {
                var result = await _apiService.PostAsync<TblPoliceStationRegistration, ApiResponse>(_endpoint + "/DeleteTblPoliceStationRegistration", tblZoneMaster);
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
                message.Error($"{ex} , Something went wrong while loading police Satation.");
                return View(new List<TblPoliceStationRegistration>());
            }

            return RedirectToAction(nameof(Index));
        }

        private bool TblPoliceStationRegistrationExists(int id)
        {
          return (_context.TblPoliceStationRegistrations?.Any(e => e.PoliceStationId == id)).GetValueOrDefault();
        }
    }
}
