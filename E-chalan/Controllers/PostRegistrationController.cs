using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using E_chalan.Models;
using E_chalan.Services.Interfaces;

namespace E_chalan.Controllers
{
    public class PostRegistrationController : Controller
    {
        private readonly PoliceChallanDrcContext _context;
        private readonly IMessageService message;
        public PostRegistrationController(PoliceChallanDrcContext context, IMessageService message)
        {
            _context = context;
            this.message = message; 
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                if (_context.tbl_post_registrations == null)
                {
                    message.Warning("tbl_post_registrations Details Not Found !!!");
                    return View(new List<tbl_post_registration>());
                }

                var realdata = await _context.tbl_post_registrations
                    .Where(x => x.is_active == true)
                    .Include(x => x.TblPoliceStationRegistration) // load related police station
                    .OrderByDescending(x => x.post_id)
                    .ToListAsync();

                message.Success("All tbl_post_registrations Details !!!");
                return View(realdata);
            }
            catch (Exception ex)
            {
                message.Error("Something went wrong while loading tbl_post_registrations.");
                return View(new List<tbl_post_registration>());
            }
        }



        public async Task<IActionResult> Details(int? id)
        {
            try
            {
                var tblHeadquarter = await _context.tbl_post_registrations
                    .FirstOrDefaultAsync(m => m.post_id == id);
                if (tblHeadquarter == null)
                {
                    message.Warning("tbl_post_registrations details not avilable !!!.");
                    return RedirectToAction("Index");
                }
                else
                {
                    var nameof = tblHeadquarter.post_name;
                    message.Success($"{nameof} Details Found  !!!.");
                    return View(tblHeadquarter);
                }

            }
            catch (Exception ex)
            {
                message.Error($" {ex}, Something went wrong while loading tbl_post_registrations.");
                return RedirectToAction("Index");
            }



          
        }


        public IActionResult Create()
        {
            // Example: Fetch data from DB
            var policeStations = _context.TblPoliceStationRegistrations.Where(x=> x.IsActive==true)
                .Select(ps => new SelectListItem
                {
                    Value = ps.PoliceStationId.ToString(),
                    Text = ps.StationName
                })
                .ToList();

            ViewBag.PoliceStations = policeStations;

            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("post_id,post_name,latitude,longitude,address,mobile_no,email_id,police_station_id,is_active,created_by,created_date,updated_by,updated_date")] tbl_post_registration typechalan)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int maxId = _context.tbl_post_registrations.Any() ? _context.tbl_post_registrations.Max(x => x.post_id) : 0;
                    int max = maxId + 1;

                    typechalan.post_id = max;
                    typechalan.is_active = true;
                    typechalan.created_by = "NA";
                    typechalan.created_date = DateTime.Now;
                    typechalan.updated_by = "NA";
                    typechalan.updated_date = DateTime.Now;

                    _context.tbl_post_registrations.Add(typechalan);
                    await _context.SaveChangesAsync();
                    message.Success($"{typechalan.post_name} post Created Successfully !!!");
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    message.Warning($" Please Fill All Required Feilds !!!");
                    return View(typechalan);
                }
            }
            catch (Exception ex)
            {
                message.Error($" {ex}, Something went wrong while loading tbl_post_registrations.");
                return View(typechalan);
            }
        }

        public async Task<IActionResult> Edit(int? id)
        {
            try
            {
                if (id == null)
                {
                    message.Warning("Invalid post registration ID.");
                    return RedirectToAction("Index");
                }

                var tblHeadquarter = await _context.tbl_post_registrations
                    .FirstOrDefaultAsync(m => m.post_id == id);

                if (tblHeadquarter == null)
                {
                    message.Warning("tbl_post_registrations details not available !!!.");
                    return RedirectToAction("Index");
                }

                // Load Police Station list for dropdown
                ViewBag.PoliceStations = _context.TblPoliceStationRegistrations
                    .Select(ps => new SelectListItem
                    {
                        Value = ps.PoliceStationId.ToString(),
                        Text = ps.StationName
                    })
                    .ToList();

                message.Success($"{tblHeadquarter.post_name} Details Found !!!.");
                return View(tblHeadquarter);
            }
            catch (Exception ex)
            {
                message.Error($"{ex}, Something went wrong while loading tbl_post_registrations.");
                return RedirectToAction("Index");
            }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("post_id,post_name,latitude,longitude,address,mobile_no,email_id,police_station_id,is_active,created_by,created_date,updated_by,updated_date")] tbl_post_registration tblHeadquarter)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    tblHeadquarter.updated_date = DateTime.Now;
                    tblHeadquarter.created_by = "NA";
                    tblHeadquarter.updated_by = "NA";
                    _context.Update(tblHeadquarter);
                    await _context.SaveChangesAsync();
                    message.Success($"{tblHeadquarter.post_name} tbl_post_registration Update Successfully !!!");
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    message.Warning($" Please Fill All Required Feilds !!!");
                    return View(tblHeadquarter);
                }
            }
            catch (Exception ex)
            {
                message.Error($" {ex}, Something went wrong while loading tbl_post_registration.");
                return View(tblHeadquarter);
            }
        }

        public async Task<IActionResult> Delete(int? id)
        {
            try
            {
                var tblHeadquarter = await _context.tbl_post_registrations
               .FirstOrDefaultAsync(m => m.post_id == id);
                if (tblHeadquarter == null)
                {
                    message.Warning($"tbl_post_registration Details Not Found !!!.");
                    return RedirectToAction(nameof(Index));
                }
                message.Warning($" Are you sure you want to delete this record.");
                return View(tblHeadquarter);
            }
            catch (Exception ex)
            {
                message.Error($" {ex}, Something went wrong while loading tbl_post_registration.");
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var chk = await _context.tbl_post_registrations.FirstOrDefaultAsync(x => x.post_id == id);
                if (chk != null)
                {
                    chk.is_active = false;
                    chk.updated_by = "NA";
                    chk.updated_date = DateTime.Now;
                    _context.Entry(chk).State = EntityState.Modified;
                    await _context.SaveChangesAsync();
                    message.Warning($"tbl_post_registrations Deleted Successfully...!!!");
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    message.Warning($"tbl_post_registrations Not Found ...!!!");
                    return RedirectToAction(nameof(Index));
                }

            }
            catch (Exception ex)
            {
                message.Error($" {ex}, Something went wrong while loading tbl_post_registrations.");
                return RedirectToAction(nameof(Index));
            }
        }

        private bool tbl_post_registrationExists(int id)
        {
          return (_context.tbl_post_registrations?.Any(e => e.post_id == id)).GetValueOrDefault();
        }
    }
}
