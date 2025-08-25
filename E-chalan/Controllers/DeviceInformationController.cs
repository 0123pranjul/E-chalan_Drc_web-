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
using E_chalan.Models.DTO;
using NuGet.Protocol.Core.Types;

namespace E_chalan.Controllers
{
    public class DeviceInformationController : Controller
    {
        private readonly PoliceChallanDrcContext _context;
        private readonly IMessageService message;
        private readonly string _endpoint = "api/TblZoneMasters";
        private readonly string _endpointHead = "api/TblHeadquarters";
        private readonly IApiService _apiService;
        private readonly IOptions<ApiSettings> _apiSettings;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public DeviceInformationController(PoliceChallanDrcContext context, IMessageService message, IApiService apiService, IOptions<ApiSettings> apiSettings, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            this.message = message;
            _apiService = apiService;
            _apiSettings = apiSettings;
            _httpContextAccessor = httpContextAccessor;
        }
        //public async Task<IActionResult> Index()
        //{
        //    var endpoint = "api/Device/Get_device_information";
        //    var result = await _apiService.GetReturnDataAsync<List<tbl_device_information>>(endpoint);

        //    if (result != null && result.IsSuccess)
        //    {
        //        return View(result.Data);
        //    }

        //    ViewBag.ErrorMessage = result?.Mesg ?? "Error fetching device information.";
        //    return View(new List<tbl_device_information>());
        //}

        public async Task<IActionResult> Index()
        {
            var result = await _context.tbl_device_informations.AsNoTracking().ToListAsync();
                return View(result);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateDevice(tbl_device_information model)
        {
            if (ModelState.IsValid)
            {
                var device = await _context.tbl_device_informations.FindAsync(model.srno);
                if (device == null)
                {
                    TempData["Error"] = "Device not found!";
                    return RedirectToAction("Index");
                }

                device.device_imei_1 = model.device_imei_1;
                device.updated_date = DateTime.Now;
                device.updated_by = "Admin";

                _context.Update(device);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Device updated successfully!";
                return RedirectToAction("Index");
            }

            TempData["Error"] = "Invalid data!";
            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id, bool isActive)
        {
            var device = await _context.tbl_device_informations.FindAsync(id);
            if (device == null)
            {
                return Json(new { success = false });
            }

            device.is_active = isActive;
            device.updated_date = DateTime.Now;
            device.updated_by = "Admin"; // logged user if available

            _context.Update(device);
            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }
        // Mapping Page
        public async Task<IActionResult> Mappingdata(int id)
        {
            var device = await _context.tbl_device_informations
                .FirstOrDefaultAsync(x => x.srno == id);
            if (device == null) return NotFound();

            var users = await _context.TblUserMasters.AsNoTracking()
      .GroupJoin(_context.TblHeadquarters.AsNoTracking(),
          u => u.HeadquarterId,
          h => h.HeadquarterId,
          (u, hq) => new { u, hq })
      .SelectMany(x => x.hq.DefaultIfEmpty(), (x, hq) => new { x.u, hq })
      .GroupJoin(_context.TblZoneMasters.AsNoTracking(),
          x => x.u.ZoneId,
          z => z.ZoneId,
          (x, z) => new { x.u, x.hq, z })
      .SelectMany(x => x.z.DefaultIfEmpty(), (x, z) => new { x.u, x.hq, z })
      .GroupJoin(_context.TblPoliceStationRegistrations.AsNoTracking(),
          x => x.u.PoliceStationId,
          ps => ps.PoliceStationId,
          (x, ps) => new { x.u, x.hq, x.z, ps })
      .SelectMany(x => x.ps.DefaultIfEmpty(), (x, ps) => new { x.u, x.hq, x.z, ps })
      .GroupJoin(_context.tbl_post_registrations.AsNoTracking(),
          x => x.u.postid,
          p => p.post_id,
          (x, p) => new { x.u, x.hq, x.z, x.ps, p })
      .SelectMany(x => x.p.DefaultIfEmpty(), (x, p) => new { x.u, x.hq, x.z, x.ps, p })
      .Select(x => new UserMappingVM
      {
          UserId = x.u.UserId,
          UserName = x.u.Username,
          Name = x.u.Name + " " + x.u.lastname,
          EmailId = x.u.EmailId,
          empid = x.u.empid,
          nationalid = x.u.nationalid,
          Headquarter = x.hq != null ? x.hq.HeadquarterName : null,
          Zone = x.z != null ? x.z.ZoneName : null,
          PoliceStation = x.ps != null ? x.ps.StationName : null,
          postname = x.p != null ? x.p.post_name : null,
          IsMapped = (x.u.deviceid == device.srno)  // ✅ Mapped इस device से
      })
      .ToListAsync();

            // अब filtered list बनाओ
            var mappedUsers = users.Where(u => u.IsMapped).ToList();
            var unmappedUsers = users.Where(u => u.UserId != 0 && u.IsMapped == false &&
                                                _context.TblUserMasters.First(uu => uu.UserId == u.UserId).deviceid == null).ToList();

            var viewModel = new DeviceMappingViewModel
            {
                Srno = device.srno,
                DeviceId = device.device_id,
                DeviceName = device.device_name,
                device_imei_1 = device.device_imei_1,
                device_imei_2 = device.device_imei_2,
                model_no = device.model_no,
                company_name = device.company_name,
                version_no = device.version_no,
                MappedUsers = mappedUsers,   // ✅ current device से mapped
                UnmappedUsers = unmappedUsers  // ✅ जिनका deviceid NULL है
            };


            return View(viewModel);
        }

        [HttpPost]
        public IActionResult Mappingdata(DeviceMappingViewModel model, int[]? MappedUsersIds, int[]? UnmappedUsersIds)
        {
            int deviceId = model.Srno;  // ✅ ab direct int milega

            // Unmap users
            if (UnmappedUsersIds != null && UnmappedUsersIds.Any())
            {
                var unassignedUsers = _context.TblUserMasters
                    .Where(u => UnmappedUsersIds.Contains(u.UserId))
                    .ToList();

                foreach (var u in unassignedUsers)
                    u.deviceid = null;
            }

            // Map users
            if (MappedUsersIds != null && MappedUsersIds.Any())
            {
                var assignedUsers = _context.TblUserMasters
                    .Where(u => MappedUsersIds.Contains(u.UserId))
                    .ToList();

                foreach (var u in assignedUsers)
                    u.deviceid = deviceId;
            }

            _context.SaveChanges();
            return RedirectToAction("Index");
        }





        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.tbl_device_informations == null)
            {
                return NotFound();
            }

            var tbl_device_information = await _context.tbl_device_informations
                .FirstOrDefaultAsync(m => m.srno == id);
            if (tbl_device_information == null)
            {
                return NotFound();
            }

            return View(tbl_device_information);
        }

        // GET: DeviceInformation/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: DeviceInformation/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("srno,device_name,device_id,device_imei_1,device_imei_2,model_no,company_name,version_no,is_active,created_date,created_by,updated_date,updated_by")] tbl_device_information tbl_device_information)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tbl_device_information);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(tbl_device_information);
        }

        // GET: DeviceInformation/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.tbl_device_informations == null)
            {
                return NotFound();
            }

            var tbl_device_information = await _context.tbl_device_informations.FindAsync(id);
            if (tbl_device_information == null)
            {
                return NotFound();
            }
            return View(tbl_device_information);
        }

        // POST: DeviceInformation/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("srno,device_name,device_id,device_imei_1,device_imei_2,model_no,company_name,version_no,is_active,created_date,created_by,updated_date,updated_by")] tbl_device_information tbl_device_information)
        {
            if (id != tbl_device_information.srno)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tbl_device_information);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!tbl_device_informationExists(tbl_device_information.srno))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(tbl_device_information);
        }

        // GET: DeviceInformation/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.tbl_device_informations == null)
            {
                return NotFound();
            }

            var tbl_device_information = await _context.tbl_device_informations
                .FirstOrDefaultAsync(m => m.srno == id);
            if (tbl_device_information == null)
            {
                return NotFound();
            }

            return View(tbl_device_information);
        }

        // POST: DeviceInformation/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.tbl_device_informations == null)
            {
                return Problem("Entity set 'PoliceChallanDrcContext.tbl_device_informations'  is null.");
            }
            var tbl_device_information = await _context.tbl_device_informations.FindAsync(id);
            if (tbl_device_information != null)
            {
                _context.tbl_device_informations.Remove(tbl_device_information);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool tbl_device_informationExists(int id)
        {
            return (_context.tbl_device_informations?.Any(e => e.srno == id)).GetValueOrDefault();
        }
    }
}
