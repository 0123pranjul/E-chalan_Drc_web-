using E_chalan.Models;
using E_chalan.Models.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace E_chalan.Controllers
{
    public class RotatinalDashController : Controller
    {
        private readonly PoliceChallanDrcContext _context;

        public RotatinalDashController(PoliceChallanDrcContext context)
        {
            this._context = context;
        }
        public async Task<IActionResult> RotatinalDashBoard()
        {
            var today = DateTime.Today;

            // ✅ Today’s Data
            var todayData = await _context.TblVehicleChallanLists
                .Join(_context.TblZoneMasters,
                      challan => challan.ZoneId,
                      zone => zone.ZoneId,
                      (challan, zone) => new { challan, zone })
                .Where(x => x.challan.CreatedDate.Date == today)
                .GroupBy(x => x.zone.ZoneName)
                .Select(g => new ZoneChallanStatusChartDto
                {
                    ZoneName = g.Key,
                    PaidCount = g.Count(c => c.challan.PaymentStatus.ToLower() == "paid"),
                    UnpaidCount = g.Count(c => c.challan.PaymentStatus.ToLower() == "unpaid"),
                    RejectedCount = g.Count(c => c.challan.PaymentStatus.ToLower() == "regect")
                })
                .ToListAsync();

            // ✅ All Time Data
            var allTimeData = await _context.TblVehicleChallanLists
                .Join(_context.TblZoneMasters,
                      challan => challan.ZoneId,
                      zone => zone.ZoneId,
                      (challan, zone) => new { challan, zone })
                .GroupBy(x => x.zone.ZoneName)
                .Select(g => new ZoneChallanStatusChartDto
                {
                    ZoneName = g.Key,
                    PaidCount = g.Count(c => c.challan.PaymentStatus.ToLower() == "paid"),
                    UnpaidCount = g.Count(c => c.challan.PaymentStatus.ToLower() == "unpaid"),
                    RejectedCount = g.Count(c => c.challan.PaymentStatus.ToLower() == "regect")
                })
                .ToListAsync();

            ViewBag.TodayData = todayData;
            ViewBag.AllTimeData = allTimeData;

            return View();
        }






        //public IActionResult LUKUNGAzone()
        //{
        //    var data = GetZoneChallanData(5);
        //    return PartialView("_LUKUNGAzone", data);
        //}

        //public IActionResult FUNAzone()
        //{
        //    var data = GetZoneChallanData(4);
        //    return PartialView("_FUNAzone", data);
        //}

        //public IActionResult MONTAMBAzone()
        //{
        //    var data = GetZoneChallanData(3);
        //    return PartialView("_MONTAMBAzone", data);
        //}

        public async Task<IActionResult> TSHANGUzone()
        {
            var data = await GetZoneChallanData(3); // Zone ID = 6
            return PartialView("_TSHANGUzone", data);
        }

        private async Task<ZoneDashboardDto> GetZoneChallanData(int zoneId)
        {
            var today = DateTime.Today; //2025-08-22 14:56:00.315364
            var firstDayOfMonth = new DateTime(today.Year, today.Month, 1);
            var currentYear = today.Year;
            var tomorrow = today.AddDays(1);

            // 1. Top Officer of the Month
            var topOfficer = await _context.TblVehicleChallanLists
                .Where(x => x.CreatedDate >= firstDayOfMonth && x.ZoneId == zoneId)
                .GroupBy(x => x.CreatedBy)
                .Select(g => new
                {
                    OfficerName = g.FirstOrDefault().CreatedBy,
                    TotalAmount = g.Sum(x => x.Amount),
                    ChallanCount = g.Count()
                })
                .OrderByDescending(x => x.TotalAmount)
                .FirstOrDefaultAsync();

            // 2.Today's Data
            var todayData = await _context.TblVehicleChallanLists
      .Where(x => x.CreatedDate >= today &&
                  x.CreatedDate < tomorrow &&
                  x.ZoneId == zoneId)
      .Join(_context.TblZoneMasters,
            challan => challan.ZoneId,
            zone => zone.ZoneId,
            (challan, zone) => new { challan, zone })
      .GroupBy(x => x.zone.ZoneName)
      .Select(g => new ZoneChallanStatusChartDto
      {
          ZoneName = g.Key,
          PaidCount = g.Count(c => c.challan.PaymentStatus.ToLower() == "paid"),
          UnpaidCount = g.Count(c => c.challan.PaymentStatus.ToLower() == "unpaid"),
          RejectedCount = g.Count(c => c.challan.PaymentStatus.ToLower() == "regect")
      })
      .ToListAsync();




            // 3. Weekly Overview
            var startOfWeek = today.AddDays(-(int)today.DayOfWeek);
            var weeklyData = await _context.TblVehicleChallanLists
                .Where(x => x.CreatedDate >= startOfWeek && x.ZoneId == zoneId)
                .GroupBy(x => x.CreatedDate.DayOfWeek)
                .Select(g => new WeeklyDataDto
                {
                    Day = g.Key.ToString(),
                    TotalAmount = g.Sum(x => x.Amount ?? 0)

                })
                .ToListAsync();

            // 4. Monthly Earnings by Week
            var monthData = await _context.TblVehicleChallanLists
                .Where(x => x.CreatedDate.Month == today.Month && x.ZoneId == zoneId)
                .ToListAsync();

            var monthlyEarnings = monthData
                .GroupBy(x => CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(
                    x.CreatedDate, CalendarWeekRule.FirstDay, DayOfWeek.Monday))
                .Select(g => new MonthlyEarningDto
                {
                    WeekLabel = $"Week {g.Key}",
                    TotalAmount = g.Sum(x => x.Amount ?? 0),
                    ChallanCount = g.Count()
                })
                .ToList();

            // 5. Year-wise Challan Summary
            var yearWiseData = await _context.TblVehicleChallanLists
                .Where(x => x.CreatedDate.Year == currentYear && x.ZoneId == zoneId)
                .GroupBy(x => x.Zone.ZoneName)
                .Select(g => new ZoneChallanStatusChartDto
                {
                    ZoneName = g.Key,
                    PaidCount = g.Count(c => c.PaymentStatus.ToLower() == "Paid"),
                    UnpaidCount = g.Count(c => c.PaymentStatus.ToLower() == "UnPaid"),
                    RejectedCount = g.Count(c => c.PaymentStatus.ToLower() == "REGECT")
                })
                .ToListAsync();

            return new ZoneDashboardDto
            {
                TopOfficerName = topOfficer?.OfficerName ?? "N/A",
                TopOfficerAmount = topOfficer?.TotalAmount ?? 0,
                TodayData = todayData,
                WeeklyData = weeklyData,
                MonthlyEarnings = monthlyEarnings,
                YearWiseData = yearWiseData
            };
        }


        //private ZoneChallanStatusChartDto GetZoneChallanData(int zoneId)
        //{
        //    var data = _context.TblVehicleChallanLists
        //        .Where(x => x.ZoneId == zoneId)
        //        .GroupBy(x => x.ZoneId)
        //        .Select(g => new ZoneChallanStatusChartDto
        //        {
        //            ZoneName = _context.TblZoneMasters
        //                         .Where(z => z.ZoneId == zoneId)
        //                         .Select(z => z.ZoneName)
        //                         .FirstOrDefault(),
        //            PaidCount = g.Count(c => c.PaymentStatus.ToLower() == "paid"),
        //            UnpaidCount = g.Count(c => c.PaymentStatus.ToLower() == "unpaid"),
        //            RejectedCount = g.Count(c => c.PaymentStatus.ToLower() == "regect")
        //        })
        //        .FirstOrDefault();

        //    return data ?? new ZoneChallanStatusChartDto
        //    {
        //        ZoneName = "N/A",
        //        PaidCount = 0,
        //        UnpaidCount = 0,
        //        RejectedCount = 0
        //    };
        //}

    }
}
