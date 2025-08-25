using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using E_chalan.Models;
using E_chalan.Services.Interfaces;
using E_chalan.Services.Implementations;
using E_chalan.Services;
using Microsoft.Extensions.Options;

namespace E_chalan.Controllers
{
    public class TblZoneMastersController : Controller
    {
        private readonly PoliceChallanDrcContext _context;
        private readonly IMessageService message;
        private readonly string _endpoint = "api/TblZoneMasters";
        private readonly string _endpointHead = "api/TblHeadquarters";
        private readonly IApiService _apiService;
        private readonly IOptions<ApiSettings> _apiSettings;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public TblZoneMastersController(PoliceChallanDrcContext context, IMessageService message, IApiService apiService, IOptions<ApiSettings> apiSettings, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            this.message = message;
            _apiService = apiService;
            _apiSettings = apiSettings;
            _httpContextAccessor = httpContextAccessor;
        }


        public async Task<IActionResult> Index()
        {
            try
            {
                var zones = await _apiService.GetAllAsync<TblZoneMaster>(_endpoint + "/GetTblZoneMastersll");
                message.Success("All Zone Details !!!");
                return View(zones);
            }
            catch (Exception ex)
            {
                message.Error($"{ex} , Something went wrong while loading Zone.");
                return View(new List<TblZoneMaster>());
            }
        }


        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var zone = await _apiService.GetByIdAsync<TblZoneMaster>(_endpoint + "/GetTblZoneMaster", id);

                message.Success("Zone Details !!!");
                return View(zone);
            }
            catch (Exception ex)
            {
                message.Error($"{ex} , Something went wrong while loading Zone.");
                return View(new List<TblZoneMaster>());
            }
        }


        public async Task<IActionResult> Create()
        {
            ViewBag.ApiBaseUrl = _apiSettings.Value.BaseUrl;
            return View();
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ZoneId,ZoneName,IsActive,CreatedBy,CreatedDate,UpdatedBy,UpdatedDate,HeadquarterId")] TblZoneMaster tblZoneMaster)
        {
            if (ModelState.IsValid)
            {
                try
                {
                 var result = await _apiService.PostAsync<TblZoneMaster, ApiResponse>(_endpoint + "/PostTblZoneMaster", tblZoneMaster); 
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
                    message.Error($"{ex} , Something went wrong while loading Zone.");
                    return View(new List<TblZoneMaster>());
                }
            }

            return View(tblZoneMaster);
        }

       
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var zone = await _apiService.GetByIdAsync<TblZoneMaster>(_endpoint + "/GetTblZoneMaster", id);
                ViewBag.ApiBaseUrl = _apiSettings.Value.BaseUrl;
                message.Success("Zone Details !!!");
                return View(zone);
            }
            catch (Exception ex)
            {
                message.Error($"{ex} , Something went wrong while loading Zone.");
                return View(new List<TblZoneMaster>());
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ZoneId,ZoneName,IsActive,CreatedBy,CreatedDate,UpdatedBy,UpdatedDate,HeadquarterId")] TblZoneMaster tblZoneMaster)
        {
            if (!ModelState.IsValid)
            {
                return View(tblZoneMaster);
            }
            try
            {
                bool result = await _apiService.UpdateAsync(_endpoint + "/PutTblZoneMaster", id, tblZoneMaster);
                if (result)
                {
                    message.Success("Zone Details !!!");
                    return RedirectToAction("Index");
                }
                else
                {
                    message.Error("Failed to update zone via API."); 
                    return View(tblZoneMaster);
                }
            }
            catch(Exception ex)
            {
                message.Error($"{ex} , Something went wrong while loading Zone.");
                return View(new List<TblZoneMaster>());
            }
        
        }

        // GET: TblZoneMasters/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var zone = await _apiService.GetByIdAsync<TblZoneMaster>(_endpoint + "/GetTblZoneMaster", id);
                message.Success("Zone Details !!!");
                return View(zone);
            }
            catch (Exception ex)
            {
                message.Error($"{ex} , Something went wrong while loading Zone.");
                return View(new List<TblZoneMaster>());
            }
        }

        // POST: TblZoneMasters/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tblZoneMaster = await _context.TblZoneMasters.FindAsync(id);
            if (tblZoneMaster == null)
            {
                return NotFound();
            }
            try
            {
                var result = await _apiService.PostAsync<TblZoneMaster, ApiResponse>(_endpoint +"/DeleteTblZoneMaster", tblZoneMaster);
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
                message.Error($"{ex} , Something went wrong while loading Zone.");
                return View(new List<TblZoneMaster>());
            }

            return RedirectToAction(nameof(Index));
        }

        private bool TblZoneMasterExists(int id)
        {
            return (_context.TblZoneMasters?.Any(e => e.ZoneId == id)).GetValueOrDefault();
        }
    }
}
