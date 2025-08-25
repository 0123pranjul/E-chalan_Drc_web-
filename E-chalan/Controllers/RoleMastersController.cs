using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using E_chalan.Models;
using E_chalan.Services.ViewModel;

namespace E_chalan.Controllers
{
    public class RoleMastersController : Controller
    {
        private readonly PoliceChallanDrcContext _context;

        public RoleMastersController(PoliceChallanDrcContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
              return _context.TblRoleMasters != null ? 
                          View(await _context.TblRoleMasters.ToListAsync()) :
                          Problem("Entity set 'PoliceChallanDrcContext.TblRoleMasters'  is null.");
        }
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.TblRoleMasters == null)
            {
                return NotFound();
            }

            var tblRoleMaster = await _context.TblRoleMasters
                .FirstOrDefaultAsync(m => m.RoleId == id);
            if (tblRoleMaster == null)
            {
                return NotFound();
            }

            return View(tblRoleMaster);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("RoleId,RoleName,IsActive,CreatedBy,CreatedDate,UpdatedBy,UpdatedDate")] TblRoleMaster tblRoleMaster)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tblRoleMaster);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(tblRoleMaster);
        }
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.TblRoleMasters == null)
            {
                return NotFound();
            }

            var tblRoleMaster = await _context.TblRoleMasters.FindAsync(id);
            if (tblRoleMaster == null)
            {
                return NotFound();
            }
            return View(tblRoleMaster);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("RoleId,RoleName,IsActive,CreatedBy,CreatedDate,UpdatedBy,UpdatedDate")] TblRoleMaster tblRoleMaster)
        {
            if (id != tblRoleMaster.RoleId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tblRoleMaster);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TblRoleMasterExists(tblRoleMaster.RoleId))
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
            return View(tblRoleMaster);
        }
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.TblRoleMasters == null)
            {
                return NotFound();
            }

            var tblRoleMaster = await _context.TblRoleMasters
                .FirstOrDefaultAsync(m => m.RoleId == id);
            if (tblRoleMaster == null)
            {
                return NotFound();
            }

            return View(tblRoleMaster);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.TblRoleMasters == null)
            {
                return Problem("Entity set 'PoliceChallanDrcContext.TblRoleMasters'  is null.");
            }
            var tblRoleMaster = await _context.TblRoleMasters.FindAsync(id);
            if (tblRoleMaster != null)
            {
                _context.TblRoleMasters.Remove(tblRoleMaster);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Rolemapping()
        {
            ViewBag.Roles = new SelectList(await _context.TblRoleMasters
                .Where(r => r.IsActive == true)
                .ToListAsync(), "RoleId", "RoleName");

            ViewBag.Users = await _context.TblUserMasters
                .Where(u => u.IsActive == true)
                .Select(u => new SelectListItem
                {
                    Value = u.UserId.ToString(),
                    Text = u.Username
                }).ToListAsync();

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Rolemapping(UserRoleMappingViewModel model)
        {
            if (model.RoleId == 0 || model.SelectedUserIds == null || !model.SelectedUserIds.Any())
            {
                TempData["Error"] = "Please select a role and at least one user.";
                return RedirectToAction("Rolemapping");
            }

            try
            {
                foreach (var userId in model.SelectedUserIds)
                {
                    // Remove old mappings for this user (if any)
                    var existingRoles = _context.TblUserRoles.Where(r => r.UserId == userId);
                    _context.TblUserRoles.RemoveRange(existingRoles);

                    // Add new role mapping
                    TblUserRole newMap = new TblUserRole
                    {
                        UserId = userId,
                        RoleId = model.RoleId,
                        Parentid = model.ParentId,
                        IsActive = true,
                        CreatedDate = DateTime.Now,
                        CreatedBy = "System",
                        UpdatedDate = DateTime.Now,
                        UpdatedBy = "System"
                    };

                    _context.TblUserRoles.Add(newMap);
                }

                await _context.SaveChangesAsync();
                TempData["Success"] = "Users mapped to role successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error occurred: " + ex.Message;
            }

            return RedirectToAction("Rolemapping");
        }


        private bool TblRoleMasterExists(int id)
        {
          return (_context.TblRoleMasters?.Any(e => e.RoleId == id)).GetValueOrDefault();
        }
    }
}
