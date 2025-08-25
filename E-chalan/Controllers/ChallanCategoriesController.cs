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
    public class ChallanCategoriesController : Controller
    {
        private readonly PoliceChallanDrcContext _context;
        private readonly IMessageService message;
        private readonly string _endpoint = "api/TblChallanCategories";
        private readonly string _endpointHead = "api/TblHeadquarters";
        private readonly IApiService _apiService;
        private readonly IOptions<ApiSettings> _apiSettings;


        public ChallanCategoriesController(PoliceChallanDrcContext context, IMessageService message, IApiService apiService, IOptions<ApiSettings> apiSettings)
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
                var zones = await _apiService.GetAllAsync<TblChallanCategory>(_endpoint + "/GetTblChallanCategories");
                message.Success("All ChallanCategories Details !!!");
                return View(zones);
            }
            catch (Exception ex)
            {
                message.Error($"{ex} , Something went wrong while loading ChallanCategories.");
                return View(new List<TblChallanCategory>());
            }
        }

      
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var zone = await _apiService.GetByIdAsync<TblChallanCategory>(_endpoint + "/GetTblChallanCategory", id);
                message.Success("ChallanCategories Details !!!");
                return View(zone);
            }
            catch (Exception ex)
            {
                message.Error($"{ex} , Something went wrong while loading ChallanCategories.");
                return View(new List<TblChallanCategory>());
            }
        }

        public IActionResult Create()
        {
            return View();
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ChallanCategoryId,ChallanCategoryName,IsActive,CreatedBy,CreatedDate,UpdatedBy,UpdatedDate")] TblChallanCategory tblChallanCategory)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var result = await _apiService.PostAsync<TblChallanCategory, ApiResponse>(_endpoint + "/PostTblChallanCategory", tblChallanCategory);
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
                    message.Error($"{ex} , Something went wrong while loading ChallanCategories.");
                    return View(new List<TblChallanCategory>());
                }
            }

            return View(tblChallanCategory);
        }

        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var zone = await _apiService.GetByIdAsync<TblChallanCategory>(_endpoint + "/GetTblChallanCategory", id);
                message.Success("ChallanCategories Details !!!");
                return View(zone);
            }
            catch (Exception ex)
            {
                message.Error($"{ex} , Something went wrong while loading ChallanCategories.");
                return View(new List<TblChallanCategory>());
            }
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ChallanCategoryId,ChallanCategoryName,IsActive,CreatedBy,CreatedDate,UpdatedBy,UpdatedDate")] TblChallanCategory tblChallanCategory)
        {
            if (!ModelState.IsValid)
            {
                return View(tblChallanCategory);
            }
            try
            {
                bool result = await _apiService.UpdateAsync(_endpoint + "/PutTblChallanCategory", id, tblChallanCategory);
                if (result)
                {
                    message.Success("ChallanCategories Details !!!");
                    return RedirectToAction("Index");
                }
                else
                {
                    message.Error("Failed to update ChallanCategories via API.");
                    return View(tblChallanCategory);
                }
            }
            catch (Exception ex)
            {
                message.Error($"{ex} , Something went wrong while loading ChallanCategories.");
                return View(new List<TblChallanCategory>());
            }
        }

        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var zone = await _apiService.GetByIdAsync<TblChallanCategory>(_endpoint + "/GetTblChallanCategory", id);
                message.Success("ChallanCategories Details !!!");
                return View(zone);
            }
            catch (Exception ex)
            {
                message.Error($"{ex} , Something went wrong while loading ChallanCategories.");
                return View(new List<TblChallanCategory>());
            }
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tblZoneMaster = await _context.TblChallanCategories.FindAsync(id);
            if (tblZoneMaster == null)
            {
                return NotFound();
            }
            try
            {
                var result = await _apiService.PostAsync<TblChallanCategory, ApiResponse>(_endpoint + "/DeleteTblChallanCategory", tblZoneMaster);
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
                message.Error($"{ex} , Something went wrong while loading TblChallanCategory.");
                return View(new List<TblZoneMaster>());
            }

            return RedirectToAction(nameof(Index));
        }

        private bool TblChallanCategoryExists(int id)
        {
          return (_context.TblChallanCategories?.Any(e => e.ChallanCategoryId == id)).GetValueOrDefault();
        }
    }
}
