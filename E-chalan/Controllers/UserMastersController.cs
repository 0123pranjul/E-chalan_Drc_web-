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
using E_chalan.Documents;
using QuestPDF.Fluent;

namespace E_chalan.Controllers
{
    public class UserMastersController : Controller
    {
        private readonly PoliceChallanDrcContext _context;
        private readonly IMessageService message;
        private readonly string _endpoint = "api/TblUserMasters";
        private readonly string _endpointHead = "api/TblHeadquarters";
        private readonly IApiService _apiService;
        private readonly IOptions<ApiSettings> _apiSettings;
        private readonly IWebHostEnvironment _env;

        public UserMastersController(IWebHostEnvironment env,PoliceChallanDrcContext context, IMessageService message, IApiService apiService, IOptions<ApiSettings> apiSettings)
        {
            _env = env;
            _context = context;
            this.message = message;
            _apiService = apiService;
            _apiSettings = apiSettings;
        }
        public async Task<IActionResult> Index()
        {
            try
            {
                var zones = await _apiService.GetAllAsync<TblUserMaster>(_endpoint + "/GetTblUserMasters");
                message.Success("All UserMasters Details !!!");
                return View(zones);
            }
            catch (Exception ex)
            {
                message.Error($"{ex} , Something went wrong while loading UserMasters.");
                return View(new List<TblUserMaster>());
            }
        }
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var zone = await _apiService.GetByIdAsync<TblUserMaster>(_endpoint + "/GetTblUserMaster", id);
                message.Success("UserMaster Details !!!");
                return View(zone);
            }
            catch (Exception ex)
            {
                message.Error($"{ex} , Something went wrong while loading UserMaster.");
                return View(new List<TblUserMaster>());
            }
        }

        // GET: UserMasters/Create
        public IActionResult Create()
        {
            ViewBag.Headquarters = _context.TblHeadquarters.Where(x=> x.IsActive==true)
                .Select(h => new SelectListItem { Value = h.HeadquarterId.ToString(), Text = h.HeadquarterName })
                .ToList();

            ViewBag.Zones = _context.TblZoneMasters
                .Select(z => new SelectListItem { Value = z.ZoneId.ToString(), Text = z.ZoneName })
                .ToList();

            ViewBag.PoliceStations = _context.TblPoliceStationRegistrations
                .Select(p => new SelectListItem { Value = p.PoliceStationId.ToString(), Text = p.StationName })
                .ToList();
              ViewBag.Post = _context.tbl_post_registrations
                .Select(p => new SelectListItem { Value = p.post_id.ToString(), Text = p.post_name })
                .ToList();
            ViewBag.Roles = _context.TblRoleMasters
          .Where(r => r.IsActive == true)
          .Select(r => new SelectListItem
          {
              Value = r.RoleId.ToString(),
              Text = r.RoleName,
              Selected = r.RoleName.ToUpper() == "POLICE" // Default select if POLICE
          })
          .ToList();

            return View();
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("UserId,Username,Password,Name,MobileNo,EmailId,Address,IsActive,CreatedBy,CreatedDate,UpdatedBy,UpdatedDate,Token,HeadquarterId,ZoneId,PoliceStationId,postid,SelectedRoleId")] TblUserMaster tblUserMaster)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var result = await _apiService.PostAsync<TblUserMaster, ApiResponse>(_endpoint + "/PostTblUserMaster", tblUserMaster);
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
                    message.Error($"{ex} , Something went wrong while loading UserMaster.");
                    return View(new List<TblUserMaster>());
                }
            }

            return View(tblUserMaster);
        }
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var zone = await _apiService.GetByIdAsync<TblUserMaster>(_endpoint + "/GetTblUserMaster", id);
                message.Success("UserMaster Details !!!");
                return View(zone);
            }
            catch (Exception ex)
            {
                message.Error($"{ex} , Something went wrong while loading UserMaster.");
                return View(new List<TblUserMaster>());
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("UserId,Username,Password,Name,MobileNo,EmailId,Address,HeadquarterId,ZoneId,PoliceStationId,postid,IsActive,CreatedBy,CreatedDate,UpdatedBy,UpdatedDate,Token")] TblUserMaster tblUserMaster)
        {
            if (!ModelState.IsValid)
            {
                return View(tblUserMaster);
            }
            try
            {
                bool result = await _apiService.UpdateAsync(_endpoint + "/PutTblUserMaster", id, tblUserMaster);
                if (result)
                {
                    message.Success("UserMaster Details !!!");
                    return RedirectToAction("Index");
                }
                else
                {
                    message.Error("Failed to update UserMaster via API.");
                    return View(tblUserMaster);
                }
            }
            catch (Exception ex)
            {
                message.Error($"{ex} , Something went wrong while loading UserMaster.");
                return View(new List<TblUserMaster>());
            }
        }
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var zone = await _apiService.GetByIdAsync<TblUserMaster>(_endpoint + "/GetTblUserMaster", id);
                message.Success("UserMaster Details !!!");
                return View(zone);
            }
            catch (Exception ex)
            {
                message.Error($"{ex} , Something went wrong while loading UserMaster.");
                return View(new List<TblUserMaster>());
            }
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tblZoneMaster = await _context.TblUserMasters.FindAsync(id);
            if (tblZoneMaster == null)
            {
                return NotFound();
            }
            try
            {
                var result = await _apiService.PostAsync<TblUserMaster, ApiResponse>(_endpoint + "/DeleteTblUserMaster", tblZoneMaster);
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
                message.Error($"{ex} , Something went wrong while loading UserMaster.");
                return View(new List<TblUserMaster>());
            }

            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public JsonResult GetZonesByHeadquarter(int id)
        {
            var zones = _context.TblZoneMasters
                .Where(z => z.HeadquarterId == id)
                .Select(z => new SelectListItem
                {
                    Value = z.ZoneId.ToString(),
                    Text = z.ZoneName
                }).ToList();

            return Json(zones);
        }

        [HttpGet]
        public JsonResult GetPoliceStationsByZone(int id)
        {
            var stations = _context.TblPoliceStationRegistrations
                .Where(p => p.ZoneId == id)
                .Select(p => new SelectListItem
                {
                    Value = p.PoliceStationId.ToString(),
                    Text = p.StationName
                }).ToList();

            return Json(stations);
        }
           [HttpGet]
        public JsonResult GetPostByPolicestationId(int id)
        {
            var stations = _context.tbl_post_registrations
                .Where(p => p.police_station_id == id)
                .Select(p => new SelectListItem
                {
                    Value = p.post_id.ToString(),
                    Text = p.post_name
                }).ToList();

            return Json(stations);
        }
        public IActionResult GenerateIdCard(int id)
        {
            var user = _context.TblUserMasters.FirstOrDefault(x => x.UserId == id);
            if (user == null)
                return NotFound("User not found");

            // Default image
            string imagePath = Path.Combine(_env.WebRootPath, "images", "default-profile.png");

            // Optional: You can later use user-specific image logic here

            var document = new UserIdCardDocument(user, imagePath);
            var stream = new MemoryStream();
            document.GeneratePdf(stream);
            stream.Position = 0;

            return File(stream, "application/pdf", "IDCard.pdf");
        }
        private bool TblUserMasterExists(int id)
        {
          return (_context.TblUserMasters?.Any(e => e.UserId == id)).GetValueOrDefault();
        }
    }
}
