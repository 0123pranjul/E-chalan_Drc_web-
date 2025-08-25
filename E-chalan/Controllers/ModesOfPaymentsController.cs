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
    public class ModesOfPaymentsController : Controller
    {
        private readonly PoliceChallanDrcContext _context;
        private readonly IMessageService message;
        private readonly string _endpoint = "api/Payments";
        private readonly string _endpointHead = "api/TblHeadquarters";
        private readonly IApiService _apiService;
        private readonly IOptions<ApiSettings> _apiSettings;


        public ModesOfPaymentsController(PoliceChallanDrcContext context, IMessageService message, IApiService apiService, IOptions<ApiSettings> apiSettings)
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
                var zones = await _apiService.GetAllAsync<TblModesOfPayment>(_endpoint + "/GetTblModesOfPayments");
                message.Success("All ModesOfPayments Details !!!");
                return View(zones);
            }
            catch (Exception ex)
            {
                message.Error($"{ex} , Something went wrong while loading ModesOfPayments.");
                return View(new List<TblModesOfPayment>());
            }
        }

        // GET: ModesOfPayments/Details/5
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var zone = await _apiService.GetByIdAsync<TblModesOfPayment>(_endpoint + "/GetTblModesOfPayment", id);
                message.Success("ModesOfPayment Details !!!");
                return View(zone);
            }
            catch (Exception ex)
            {
                message.Error($"{ex} , Something went wrong while loading ModesOfPayment.");
                return View(new List<TblModesOfPayment>());
            }
        }

        public IActionResult Create()
        {
            return View();
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PaymentModeId,PaymentModeName,IsActive,CreatedBy,CreatedDate,UpdatedBy,UpdatedDate")] TblModesOfPayment tblModesOfPayment)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var result = await _apiService.PostAsync<TblModesOfPayment, ApiResponse>(_endpoint + "/PostTblModesOfPayment", tblModesOfPayment);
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
                    message.Error($"{ex} , Something went wrong while loading ModesOfPayment.");
                    return View(new List<TblModesOfPayment>());
                }
            }

            return View(tblModesOfPayment);
        }

        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var zone = await _apiService.GetByIdAsync<TblModesOfPayment>(_endpoint + "/GetTblModesOfPayment", id);
                message.Success("ModesOfPayment Details !!!");
                return View(zone);
            }
            catch (Exception ex)
            {
                message.Error($"{ex} , Something went wrong while loading ModesOfPayment.");
                return View(new List<TblModesOfPayment>());
            }
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PaymentModeId,PaymentModeName,IsActive,CreatedBy,CreatedDate,UpdatedBy,UpdatedDate")] TblModesOfPayment tblModesOfPayment)
        {
            if (!ModelState.IsValid)
            {
                return View(tblModesOfPayment);
            }
            try
            {
                bool result = await _apiService.UpdateAsync(_endpoint + "/PutTblModesOfPayment", id, tblModesOfPayment);
                if (result)
                {
                    message.Success("tblModesOfPayment Details !!!");
                    return RedirectToAction("Index");
                }
                else
                {
                    message.Error("Failed to update tblModesOfPayment via API.");
                    return View(tblModesOfPayment);
                }
            }
            catch (Exception ex)
            {
                message.Error($"{ex} , Something went wrong while loading tblModesOfPayment.");
                return View(new List<TblChallanCategory>());
            }
        }

        // GET: ModesOfPayments/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var zone = await _apiService.GetByIdAsync<TblModesOfPayment>(_endpoint + "/GetTblModesOfPayment", id);
                message.Success("ModesOfPayment Details !!!");
                return View(zone);
            }
            catch (Exception ex)
            {
                message.Error($"{ex} , Something went wrong while loading ModesOfPayment.");
                return View(new List<TblModesOfPayment>());
            }
        }

        // POST: ModesOfPayments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tblZoneMaster = await _context.TblModesOfPayments.FindAsync(id);
            if (tblZoneMaster == null)
            {
                return NotFound();
            }
            try
            {
                var result = await _apiService.PostAsync<TblModesOfPayment, ApiResponse>(_endpoint + "/DeleteTblModesOfPayment", tblZoneMaster);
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
                message.Error($"{ex} , Something went wrong while loading TblModesOfPayments.");
                return View(new List<TblModesOfPayment>());
            }

            return RedirectToAction(nameof(Index));
        }

        private bool TblModesOfPaymentExists(int id)
        {
          return (_context.TblModesOfPayments?.Any(e => e.PaymentModeId == id)).GetValueOrDefault();
        }
    }
}
