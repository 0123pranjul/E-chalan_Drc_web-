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
    public class ChallanSubCategoriesController : Controller
    {
        private readonly PoliceChallanDrcContext _context;
        private readonly IMessageService message;
        private readonly string _endpoint = "api/TblChallanSubCategories";
        private readonly string _endpointHead = "api/TblHeadquarters";
        private readonly IApiService _apiService;
        private readonly IOptions<ApiSettings> _apiSettings;


        public ChallanSubCategoriesController(PoliceChallanDrcContext context, IMessageService message, IApiService apiService, IOptions<ApiSettings> apiSettings)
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
                var zones = await _apiService.GetAllAsync<TblChallanSubCategory>(_endpoint + "/GetTblChallanSubCategories");
                message.Success("All ChallanSubCategory Details !!!");
                return View(zones);
            }
            catch (Exception ex)
            {
                message.Error($"{ex} , Something went wrong while loading ChallanSubCategory.");
                return View(new List<TblChallanSubCategory>());
            }
        }

       
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var zone = await _apiService.GetByIdAsync<TblChallanSubCategory>(_endpoint + "/GetTblChallanSubCategory", id);
                message.Success("ChallanSubCategory Details !!!");
                return View(zone);
            }
            catch (Exception ex)
            {
                message.Error($"{ex} , Something went wrong while loading ChallanSubCategory.");
                return View(new List<TblChallanSubCategory>());
            }
        }

        public IActionResult Create()
        {
            ViewBag.ApiBaseUrl = _apiSettings.Value.BaseUrl;
            return View();
        }

     
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ChallanSubCategoryId,ChallanSubCategoryName,ChallanCategoryId,IsActive,CreatedBy,CreatedDate,UpdatedBy,UpdatedDate")] TblChallanSubCategory tblChallanSubCategory)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var result = await _apiService.PostAsync<TblChallanSubCategory, ApiResponse>(_endpoint + "/PostTblChallanSubCategory", tblChallanSubCategory);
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
                    message.Error($"{ex} , Something went wrong while loading ChallanSubCategory .");
                    return View(new List<TblChallanSubCategory>());
                }
            }

            return View(tblChallanSubCategory);
        }

        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var zone = await _apiService.GetByIdAsync<TblChallanSubCategory>(_endpoint + "/GetTblChallanSubCategory", id);
                ViewBag.ApiBaseUrl = _apiSettings.Value.BaseUrl;
                message.Success("ChallanSubCategory Details !!!");
                return View(zone);
            }
            catch (Exception ex)
            {
                message.Error($"{ex} , Something went wrong while loading ChallanSubCategory.");
                return View(new List<TblChallanSubCategory>());
            }
        }

     
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ChallanSubCategoryId,ChallanSubCategoryName,ChallanCategoryId,IsActive,CreatedBy,CreatedDate,UpdatedBy,UpdatedDate")] TblChallanSubCategory tblChallanSubCategory)
        {
            if (!ModelState.IsValid)
            {
                return View(tblChallanSubCategory);
            }
            try
            {
                bool result = await _apiService.UpdateAsync(_endpoint + "/PutTblChallanSubCategory", id, tblChallanSubCategory);
                if (result)
                {
                    message.Success("ChallanSubCategory Details !!!");
                    return RedirectToAction("Index");
                }
                else
                {
                    message.Error("Failed to update ChallanSubCategory via API.");
                    return View(tblChallanSubCategory);
                }
            }
            catch (Exception ex)
            {
                message.Error($"{ex} , Something went wrong while loading ChallanSubCategory.");
                return View(new List<TblChallanSubCategory>());
            }
        }

        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var zone = await _apiService.GetByIdAsync<TblChallanSubCategory>(_endpoint + "/GetTblChallanSubCategory", id);
                ViewBag.ApiBaseUrl = _apiSettings.Value.BaseUrl;
                message.Success("ChallanSubCategory Details !!!");
                return View(zone);
            }
            catch (Exception ex)
            {
                message.Error($"{ex} , Something went wrong while loading ChallanSubCategory.");
                return View(new List<TblChallanSubCategory>());
            }
        }

    
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tblZoneMaster = await _context.TblChallanSubCategories.FindAsync(id);
            if (tblZoneMaster == null)
            {
                return NotFound();
            }
            try
            {
                var result = await _apiService.PostAsync<TblChallanSubCategory, ApiResponse>(_endpoint + "/DeleteTblChallanSubCategory", tblZoneMaster);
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
                message.Error($"{ex} , Something went wrong while loading ChallanSubCategory.");
                return View(new List<TblChallanSubCategory>());
            }

            return RedirectToAction(nameof(Index));
        }

        private bool TblChallanSubCategoryExists(int id)
        {
          return (_context.TblChallanSubCategories?.Any(e => e.ChallanSubCategoryId == id)).GetValueOrDefault();
        }
    }
}
