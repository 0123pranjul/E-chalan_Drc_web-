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
    public class HeadquartersController : Controller
    {
        private readonly PoliceChallanDrcContext _context;
        private readonly IMessageService message;

        public HeadquartersController(PoliceChallanDrcContext context, IMessageService message)
        {
            _context = context;
            this.message = message;
        }

      
        public async Task<IActionResult> Index()
        {
            try
            {
                if (_context.TblHeadquarters == null)
                {
                    message.Warning("HeadQuarters Details Not Found !!!");
                }
                var realdata = await _context.TblHeadquarters.Where(x => x.IsActive == true).OrderByDescending(x => x.HeadquarterId).ToListAsync();
                message.Success("All HeadQuarters Details !!!");
                return View(realdata);
            }
            catch (Exception ex)
            {
                message.Error("Something went wrong while loading headquarters.");
                return View(new List<TblHeadquarter>());
            }
        }

      
        public async Task<IActionResult> Details(int? id)
        {
            try
            {
                var tblHeadquarter = await _context.TblHeadquarters
                    .FirstOrDefaultAsync(m => m.HeadquarterId == id);
                if (tblHeadquarter == null)
                {
                    message.Warning("headquarters details not avilable !!!.");
                    return RedirectToAction("Index");
                }
                else
                {
                     var nameof  = tblHeadquarter.HeadquarterName;
                    message.Success($"{nameof} Details Found  !!!.");
                    return View(tblHeadquarter);
                }
              
            }
            catch(Exception ex) 
            {
                message.Error($" {ex}, Something went wrong while loading headquarters.");
                return RedirectToAction("Index");
            }
        }

    
        public IActionResult Create()
        {
            message.Success("Please Fill All Required Feilds !!!");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create([Bind("HeadquarterId,HeadquarterName,IsActive,CreatedBy,CreatedDate,UpdatedBy,UpdatedDate")] TblHeadquarter typechalan)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int maxId = _context.TblHeadquarters.Any() ? _context.TblHeadquarters.Max(x => x.HeadquarterId) : 0;
                    int max = maxId + 1;

                    typechalan.HeadquarterId = max;
                    typechalan.IsActive = true;
                    typechalan.CreatedBy = typechalan.CreatedBy;
                    typechalan.CreatedDate = DateTime.Now;
                    typechalan.UpdatedBy = "NA";
                    typechalan.UpdatedDate = DateTime.Now;

                    _context.TblHeadquarters.Add(typechalan);
                    await _context.SaveChangesAsync();
                    message.Success($"{typechalan.HeadquarterName} HeadQuarters Created Successfully !!!");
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
                message.Error($" {ex}, Something went wrong while loading headquarters.");
                return View(typechalan);
            }

        }

      
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.TblHeadquarters == null)
            {
                return NotFound();
            }

            var tblHeadquarter = await _context.TblHeadquarters.FindAsync(id);
            if (tblHeadquarter == null)
            {
                return NotFound();
            }
            return View(tblHeadquarter);
        }

       
        [HttpPost]
        public async Task<IActionResult> Edit(int id, [Bind("HeadquarterId,HeadquarterName,IsActive,CreatedBy,CreatedDate,UpdatedBy,UpdatedDate")] TblHeadquarter tblHeadquarter)
        {
            try
            {
                if (ModelState.IsValid)
                {
                        tblHeadquarter.UpdatedDate = DateTime.Now;
                        tblHeadquarter.CreatedBy = tblHeadquarter.CreatedBy;
                        tblHeadquarter.UpdatedBy = tblHeadquarter.UpdatedBy;
                        _context.Update(tblHeadquarter);
                        await _context.SaveChangesAsync();
                        message.Success($"{tblHeadquarter.HeadquarterName} HeadQuarters Update Successfully !!!");
                        return RedirectToAction(nameof(Index));
                }
                else
                {
                    message.Warning($" Please Fill All Required Feilds !!!");
                    return View(tblHeadquarter);
                }
            }
            catch(Exception ex)
            {
                message.Error($" {ex}, Something went wrong while loading headquarters.");
                return View(tblHeadquarter);
            }
        }

       
        public async Task<IActionResult> Delete(int? id)
        {
            try
            {
                var tblHeadquarter = await _context.TblHeadquarters
               .FirstOrDefaultAsync(m => m.HeadquarterId == id);
                if (tblHeadquarter == null)
                {
                    message.Warning($"Headquarters Details Not Found !!!.");
                    return RedirectToAction(nameof(Index));
                }
                message.Warning($" Are you sure you want to delete this record.");
                return View(tblHeadquarter);
            }
            catch(Exception ex)
            {
                message.Error($" {ex}, Something went wrong while loading headquarters.");
                return RedirectToAction(nameof(Index));
            }
           
        }

     
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var chk = await _context.TblHeadquarters.FirstOrDefaultAsync(x=> x.HeadquarterId ==id);
                if (chk != null)
                {
                    chk.IsActive = false;
                    chk.UpdatedBy = "NA";
                    chk.UpdatedDate = DateTime.Now;
                    _context.Entry(chk).State = EntityState.Modified;
                    await _context.SaveChangesAsync();
                    message.Warning($"Headquaters Deleted Successfully...!!!");
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    message.Warning($"Headquaters Not Found ...!!!");
                    return RedirectToAction(nameof(Index));
                }
              
            }
            catch(Exception ex)
            {
                message.Error($" {ex}, Something went wrong while loading headquarters.");
                return RedirectToAction(nameof(Index));
            }
         
        }

        private bool TblHeadquarterExists(int id)
        {
          return (_context.TblHeadquarters?.Any(e => e.HeadquarterId == id)).GetValueOrDefault();
        }
    }
}
