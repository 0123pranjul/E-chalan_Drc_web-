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
    public class ChallanTypeMastersController : Controller
    {
        private readonly PoliceChallanDrcContext _context;
        private readonly IMessageService message;
        private readonly string _endpoint = "api/ChallanType";
        private readonly string _endpointHead = "api/TblHeadquarters";
        private readonly IApiService _apiService;
        private readonly IOptions<ApiSettings> _apiSettings;


        public ChallanTypeMastersController(PoliceChallanDrcContext context, IMessageService message, IApiService apiService, IOptions<ApiSettings> apiSettings)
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
                var zones = await _apiService.GetAllAsync<TblChallanTypeMaster>(_endpoint + "/GetTblChallanTypeMasters");
                message.Success("All ChallanType Details !!!");
                return View(zones);
            }
            catch (Exception ex)
            {
                message.Error($"{ex} , Something went wrong while loading ChallanType.");
                return View(new List<TblChallanTypeMaster>());
            }
        }

      
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var zone = await _apiService.GetByIdAsync<TblChallanTypeMaster>(_endpoint + "/GetTblChallanTypeMaster", id);
                message.Success("ChallanType Details !!!");
                return View(zone);
            }
            catch (Exception ex)
            {
                message.Error($"{ex} , Something went wrong while loading ChallanType.");
                return View(new List<TblChallanTypeMaster>());
            }
        }

       
        public IActionResult Create()
        {

            ViewBag.ApiBaseUrl = _apiSettings.Value.BaseUrl;
            return View();
        }

 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ChallanTypeId,ChallanTypeName,MinAmount,MaxAmount,ChallanCategoryId,ChallanSubCategoryId,IsActive,CreatedBy,CreatedDate,UpdatedBy,UpdatedDate")] TblChallanTypeMaster tblChallanTypeMaster)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var result = await _apiService.PostAsync<TblChallanTypeMaster, ApiResponse>(_endpoint + "/PostTblChallanTypeMaster", tblChallanTypeMaster);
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
                    message.Error($"{ex} , Something went wrong while loading ChallanTypeMaster .");
                    return View(new List<TblChallanTypeMaster>());
                }
            }

            return View(tblChallanTypeMaster);
        }

     
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var zone = await _apiService.GetByIdAsync<TblChallanTypeMaster>(_endpoint + "/GetTblChallanTypeMaster", id);
                ViewBag.ApiBaseUrl = _apiSettings.Value.BaseUrl;
                message.Success("ChallanType Details !!!");
                return View(zone);
            }
            catch (Exception ex)
            {
                message.Error($"{ex} , Something went wrong while loading ChallanType.");
                return View(new List<TblChallanTypeMaster>());
            };
        }

      
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ChallanTypeId,ChallanTypeName,MinAmount,MaxAmount,ChallanCategoryId,ChallanSubCategoryId,IsActive,CreatedBy,CreatedDate,UpdatedBy,UpdatedDate")] TblChallanTypeMaster tblChallanTypeMaster)
        {
            if (!ModelState.IsValid)
            {
                return View(tblChallanTypeMaster);
            }
            try
            {
                bool result = await _apiService.UpdateAsync(_endpoint + "/PutTblChallanTypeMaster", id, tblChallanTypeMaster);
                if (result)
                {
                    message.Success("ChallanTypeMaster Details !!!");
                    return RedirectToAction("Index");
                }
                else
                {
                    message.Error("Failed to update ChallanTypeMaster via API.");
                    return View(tblChallanTypeMaster);
                }
            }
            catch (Exception ex)
            {
                message.Error($"{ex} , Something went wrong while loading ChallanTypeMaster.");
                return View(new List<TblChallanTypeMaster>());
            }
        }

       
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var zone = await _apiService.GetByIdAsync<TblChallanTypeMaster>(_endpoint + "/GetTblChallanTypeMaster", id);
                ViewBag.ApiBaseUrl = _apiSettings.Value.BaseUrl;
                message.Success("ChallanType Details !!!");
                return View(zone);
            }
            catch (Exception ex)
            {
                message.Error($"{ex} , Something went wrong while loading ChallanType.");
                return View(new List<TblChallanTypeMaster>());
            }
        }

       
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tblZoneMaster = await _context.TblChallanTypeMasters.FindAsync(id);
            if (tblZoneMaster == null)
            {
                return NotFound();
            }
            try
            {
                var result = await _apiService.PostAsync<TblChallanTypeMaster, ApiResponse>(_endpoint + "/DeleteTblChallanTypeMaster", tblZoneMaster);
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
                message.Error($"{ex} , Something went wrong while loading DeleteTblChallanTypeMaster.");
                return View(new List<TblChallanSubCategory>());
            }

            return RedirectToAction(nameof(Index));
        }

        private bool TblChallanTypeMasterExists(int id)
        {
          return (_context.TblChallanTypeMasters?.Any(e => e.ChallanTypeId == id)).GetValueOrDefault();
        }
    }
}
