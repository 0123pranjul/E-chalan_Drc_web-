using E_chalan.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace E_chalan.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class BasicController : ControllerBase
    {
        private readonly PoliceChallanDrcContext _context;

        public BasicController(PoliceChallanDrcContext context)
        {
            this._context = context;
        }
        [HttpGet("search")]
        public IActionResult SearchChallan([FromQuery] string type, [FromQuery] string value)
        {
            if (string.IsNullOrEmpty(type) || string.IsNullOrEmpty(value))
            {
                return BadRequest(new { message = "Search type and value are required." });
            }

            IQueryable<TblVehicleChallanList> query = _context.TblVehicleChallanLists;

            switch (type.ToLower())
            {
                case "challannumber":
                    query = query.Where(c => c.ChallanNo == value);
                    break;

                case "vehiclenumber":
                    query = query.Where(c => c.VehicleNo == value);
                    break;

                case "dlnumber":
                    query = query.Where(c => c.DlNo == value);
                    break;

                default:
                    return BadRequest(new { message = "Invalid search type." });
            }

            var result = query
                .Select(c => new
                {
                    c.ChallanNo,
                    c.ViolatorName,
                    c.VehicleNo,
                    c.DlNo,
                    c.Amount,
                    c.PaymentStatus,
                    c.CreatedDate,
                    c.ZoneId
                })
                .FirstOrDefault();

            if (result == null)
            {
                return NotFound(new { message = "No challan found for the given details." });
            }

            return Ok(result);
        }
        [HttpGet("GetCollectionSummary")]
        public IActionResult GetCollectionSummary(DateTime fromDate, DateTime toDate)
        {
            var summary = _context.TblChallanPayments
                .Where(p => p.CreatedDate.HasValue &&
                            p.CreatedDate.Value.Date >= fromDate &&
                            p.CreatedDate.Value.Date <= toDate)
                .GroupBy(p => p.CreatedDate.Value.Date)
                .Select(g => new
                {
                    Date = g.Key,
                    TotalAmount = g.Sum(x => x.PaymentAmount) ?? 0,
                    Count = g.Count()
                })
                .OrderBy(x => x.Date)
                .ToList();

            return Ok(summary);
        }


    }
}
