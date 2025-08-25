using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using E_chalan.Models;

namespace E_chalan.Controllers
{
    public class ExpendVehicleChallanController : Controller
    {
        private readonly PoliceChallanDrcContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public ExpendVehicleChallanController(PoliceChallanDrcContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;

        }


        public async Task<IActionResult> CourtData()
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
                    (challan.PaymentStatus == "UnPaid" && challan.InvoiceType=="Challan"))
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
        public async Task<IActionResult> Details(string id)
        {
            if (id == null || _context.TblVehicleChallanLists == null)
            {
                return NotFound();
            }

            var tblVehicleChallanList = await _context.TblVehicleChallanLists
                .Include(t => t.ChallanType)
                .Include(t => t.Zone)
                .FirstOrDefaultAsync(m => m.ChallanNo == id);
            if (tblVehicleChallanList == null)
            {
                return NotFound();
            }

            return View(tblVehicleChallanList);
        }

        public IActionResult Create()
        {
            ViewData["ChallanTypeId"] = new SelectList(_context.TblChallanTypeMasters, "ChallanTypeId", "ChallanTypeId");
            ViewData["ZoneId"] = new SelectList(_context.TblZoneMasters, "ZoneId", "ZoneId");
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Sno,ChallanNo,ViolatorName,ChallanTypeId,ZoneId,DlNo,RcNo,VehicleNo,MobileNo,Amount,finalamount,InvoiceType,remark,Photo,Video,Audio,PaymentStatus,IsActive,CreatedBy,CreatedDate,UpdatedBy,UpdatedDate")] TblVehicleChallanList tblVehicleChallanList)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tblVehicleChallanList);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(CourtData));
            }
            ViewData["ChallanTypeId"] = new SelectList(_context.TblChallanTypeMasters, "ChallanTypeId", "ChallanTypeId", tblVehicleChallanList.ChallanTypeId);
            ViewData["ZoneId"] = new SelectList(_context.TblZoneMasters, "ZoneId", "ZoneId", tblVehicleChallanList.ZoneId);
            return View(tblVehicleChallanList);
        }

        // GET: ExpendVehicleChallan/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null || _context.TblVehicleChallanLists == null)
            {
                return NotFound();
            }

            var tblVehicleChallanList = await _context.TblVehicleChallanLists.FindAsync(id);
            if (tblVehicleChallanList == null)
            {
                return NotFound();
            }
            var datazone = await _context.TblZoneMasters.AsNoTracking().Where(x => x.ZoneId == tblVehicleChallanList.ZoneId).Select(x=> x.ZoneName).FirstOrDefaultAsync();
            var chalantype = await _context.TblChallanTypeMasters.AsNoTracking().Where(x => x.ChallanTypeId == tblVehicleChallanList.ChallanTypeId).Select(x=> x.ChallanTypeName).FirstOrDefaultAsync();
            ViewData["ChallanTypeId"] = chalantype;
            ViewData["ZoneId"] = datazone;
            return View(tblVehicleChallanList);
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("Sno,ChallanNo,finalamount,remark,UpdatedBy,UpdatedDate")] TblVehicleChallanList tblVehicleChallanList)
        {
            if (id != tblVehicleChallanList.ChallanNo)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var chk = await _context.TblVehicleChallanLists.FirstOrDefaultAsync(x => x.ChallanNo == id);
                    if (chk != null)
                    {
                        chk.finalamount = tblVehicleChallanList.finalamount;
                        chk.remark = tblVehicleChallanList.remark;
                        chk.UpdatedBy = tblVehicleChallanList.UpdatedBy;
                        chk.PaymentStatus ="ApprovedByCourt";
                        chk.UpdatedDate = DateTime.Now;
                        _context.Entry(chk).State = EntityState.Modified;
                        await _context.SaveChangesAsync();
                    }
                      
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TblVehicleChallanListExists(tblVehicleChallanList.ChallanNo))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(CourtData));
            }
            ViewData["ChallanTypeId"] = new SelectList(_context.TblChallanTypeMasters, "ChallanTypeId", "ChallanTypeId", tblVehicleChallanList.ChallanTypeId);
            ViewData["ZoneId"] = new SelectList(_context.TblZoneMasters, "ZoneId", "ZoneId", tblVehicleChallanList.ZoneId);
            return RedirectToAction("CourtData", "ExpendVehicleChallan");
        }


        public async Task<IActionResult> Delete(string id)
        {
            if (id == null || _context.TblVehicleChallanLists == null)
            {
                return NotFound();
            }

            var username = HttpContext.Session.GetString("Username");

            var chk = await _context.TblVehicleChallanLists.FirstOrDefaultAsync(x => x.ChallanNo == id);
            if (chk != null)
            {
                chk.UpdatedBy = username;
                chk.PaymentStatus = "ApprovedByCourt";
                chk.UpdatedDate = DateTime.Now;
                _context.Entry(chk).State = EntityState.Modified;
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("CourtData", "ExpendVehicleChallan");
        }

    
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            if (_context.TblVehicleChallanLists == null)
            {
                return Problem("Entity set 'PoliceChallanDrcContext.TblVehicleChallanLists'  is null.");
            }
            var tblVehicleChallanList = await _context.TblVehicleChallanLists.FindAsync(id);
            if (tblVehicleChallanList != null)
            {
                _context.TblVehicleChallanLists.Remove(tblVehicleChallanList);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TblVehicleChallanListExists(string id)
        {
          return (_context.TblVehicleChallanLists?.Any(e => e.ChallanNo == id)).GetValueOrDefault();
        }
    }
}
