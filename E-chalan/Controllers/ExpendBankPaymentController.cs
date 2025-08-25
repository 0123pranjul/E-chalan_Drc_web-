using E_chalan.Models.DTO;
using E_chalan.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace E_chalan.Controllers
{
    public class ExpendBankPaymentController : Controller
    {
        private readonly PoliceChallanDrcContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public ExpendBankPaymentController(PoliceChallanDrcContext context, IHttpContextAccessor httpContextAccessor)
        {
            this._context = context;
            _httpContextAccessor = httpContextAccessor;
        }
        //public async Task<IActionResult> BankDATA()
        //{
        //    var userZoneId = HttpContext.Session.GetString("Username");
        //    var userPoliceStationId = HttpContext.Session.GetString("Username");
        //    var policeChallanDrcContext = _context.TblVehicleChallanLists.Where(x=>x.PaymentStatus=="UnPaid" || x.PaymentStatus== "ApprovedByCourt").Include(t => t.ChallanType).Include(t => t.Zone).OrderByDescending(x => x.Sno);
        //    return View(await policeChallanDrcContext.ToListAsync());
        //}
        public async Task<IActionResult> BankDATA()
        {
            int? zoneId = null;
            int? policeStationId = null;

            var zoneIdStr = HttpContext.Session.GetString("ZoneId");
            var policeStationIdStr = HttpContext.Session.GetString("PoliceStationId");

            if (int.TryParse(zoneIdStr, out int zid))
                zoneId = zid;

            if (int.TryParse(policeStationIdStr, out int pid))
                policeStationId = pid;

            if (zoneId == null || policeStationId == null)
            {
                return Unauthorized(); // or RedirectToAction("Login")
            }

            var challanData = await _context.TblVehicleChallanLists
                .Where(challan =>
                    (challan.PaymentStatus == "UnPaid" || challan.PaymentStatus == "ApprovedByCourt") && challan.InvoiceType=="Challan")
                .Join(
                    _context.TblPoliceStationRegistrations,
                    challan => challan.ZoneId,
                    station => station.ZoneId,
                    (challan, station) => new { challan, station }
                )
                .Where(joined => joined.station.PoliceStationId == policeStationId)
                .OrderByDescending(joined => joined.challan.Sno)
                .Select(joined => joined.challan)
                .Include(c => c.ChallanType)
                .Include(c => c.Zone)
                .ToListAsync();

            return View(challanData);
        }
        [HttpGet]
        public async Task<IActionResult> BankPayment(string? ChallanNo)
        {
            if (ChallanNo == null)
            {
                return NotFound();
            }

            var challan = await _context.TblVehicleChallanLists.FindAsync(ChallanNo);
            if (challan == null)
            {
                return NotFound();
            }

            var viewModel = new ChallanPaymentViewModel
            {
                ChallanDetails = challan,
                PaymentDetails = new TblChallanPayment
                {
                    ChallanNo = challan.ChallanNo,
                    PaymentStatus = "Pending"
                },
                PaymentModes = await _context.TblModesOfPayments
                                    .Select(x => new SelectListItem
                                    {
                                        Value = x.PaymentModeId.ToString(),
                                        Text = x.PaymentModeName
                                    }).ToListAsync()
            };

            ViewBag.ChallanTypeId = await _context.TblChallanTypeMasters
            .Where(x => x.ChallanTypeId == challan.ChallanTypeId)
                .Select(x => x.ChallanTypeName).FirstOrDefaultAsync();

            ViewBag.ZoneId = await _context.TblZoneMasters
                .Where(x => x.ZoneId == challan.ZoneId)
                .Select(x => x.ZoneName).FirstOrDefaultAsync();

            return View(viewModel);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitPayment(ChallanPaymentViewModel model)
        {
            var username = HttpContext.Session.GetString("Username");
            bool Exists = await _context.TblChallanPayments
                .AnyAsync(e => e.ChallanNo == model.PaymentDetails.ChallanNo);
            if (Exists)
            {
                string ConflictMsg = "Challan No. already exists.";
                if (model?.PaymentDetails != null)
                {
                    string ddd = model.PaymentDetails.ChallanNo;
                    var challan = await _context.TblVehicleChallanLists.AsNoTracking().Where(x => x.ChallanNo == ddd).FirstOrDefaultAsync();
                    if (challan == null)
                    {
                        return NotFound();
                    }
                    var viewModel = new ChallanPaymentViewModel
                    {
                        ChallanDetails = challan,
                        PaymentDetails = new TblChallanPayment
                        {
                            ChallanNo = challan.ChallanNo,
                            PaymentStatus = "Pending"
                        },
                        PaymentModes = await _context.TblModesOfPayments
                                            .Select(x => new SelectListItem
                                            {
                                                Value = x.PaymentModeId.ToString(),
                                                Text = x.PaymentModeName
                                            }).ToListAsync()
                    };
                    ViewBag.ChallanTypeId = await _context.TblChallanTypeMasters
                        .Where(x => x.ChallanTypeId == challan.ChallanTypeId)
                        .Select(x => x.ChallanTypeName).FirstOrDefaultAsync();

                    ViewBag.ZoneId = await _context.TblZoneMasters
                        .Where(x => x.ZoneId == challan.ZoneId)
                        .Select(x => x.ZoneName).FirstOrDefaultAsync();

                    return RedirectToAction("BankDATA");
                }
                else
                {
                    ModelState.AddModelError("", "Invalid payment details submitted.");
                    return View("DgradPayment", model);
                }
            }
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                int maxId = _context.TblChallanPayments.Any() ? _context.TblChallanPayments.Max(e => e.ChallanPaymentId) : 0;
                int max = maxId + 1;
                model.PaymentDetails.ChallanPaymentId = max;
                model.PaymentDetails.IsActive = true;
                model.PaymentDetails.CreatedDate = DateTime.Now;
                model.PaymentDetails.CreatedBy = username;
                model.PaymentDetails.UpdatedBy = "NA";
                model.PaymentDetails.PaymentStatus = "Paid";
                model.PaymentDetails.UpdatedDate = DateTime.Now;
                _context.TblChallanPayments.Add(model.PaymentDetails);
                var chk = await _context.TblVehicleChallanLists
                    .FirstOrDefaultAsync(x => x.ChallanNo == model.PaymentDetails.ChallanNo);
                if (chk != null)
                {
                    chk.PaymentStatus = "Paid";
                    chk.UpdatedDate = DateTime.Now;
                    _context.Entry(chk).State = EntityState.Modified;
                }
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                TempData["Success"] = "Payment recorded successfully!";
                return RedirectToAction("BankDATA");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                ModelState.AddModelError("", "Error occurred while processing payment. Please try again.");
            }
            model.PaymentModes = await _context.TblModesOfPayments
                                    .Select(x => new SelectListItem
                                    {
                                        Value = x.PaymentModeId.ToString(),
                                        Text = x.PaymentModeName
                                    }).ToListAsync();
            return View("DgradPayment", model);
        }


        public async Task<IActionResult> BankCllection()
        {
            var today = DateTime.Today;
            var username = HttpContext.Session.GetString("Username");

            var todaysPayments = await _context.TblChallanPayments
                .Where(p => p.CreatedDate.HasValue && p.CreatedDate.Value.Date == today && p.IsActive == true && p.CreatedBy == username)
                .Include(p => p.ChallanNoNavigation)
                .Include(p => p.PaymentMode)
                .ToListAsync();

            // Count of today's challans
            int challanCountToday = todaysPayments.Count;

            // Total amount collected today
            decimal totalCollectionToday = todaysPayments.Sum(p => p.PaymentAmount ?? 0);

            ViewBag.TotalChallanCount = challanCountToday;
            ViewBag.TotalCollection = totalCollectionToday;

            return View(todaysPayments); // Send data to View
        }

    }
}
