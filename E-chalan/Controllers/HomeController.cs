using System.Data;
using System.Diagnostics;
using System.Security.Claims;
using E_chalan.Models;
using E_chalan.Models.DTO;
using E_chalan.Services.Interfaces;
using E_chalan.Services.ModelDto;
using E_chalan.Services.ViewModel;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace E_chalan.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IApiService _apiService;
        private readonly PoliceChallanDrcContext _context;
        private readonly string _endpoint = "api/Login";
        private readonly IHttpContextAccessor _httpContextAccessor;
        public HomeController(ILogger<HomeController> logger, IApiService apiService, PoliceChallanDrcContext context, IHttpContextAccessor httpContextAccessor)
        {
            _logger = logger;
            this._apiService = apiService;
            this._context = context;
            _httpContextAccessor = httpContextAccessor;

        }
        [HttpGet]
        public IActionResult Dashboard()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult AccessDenied()
        {
            return View();
        }
        public async Task<IActionResult> Login(LoginRequest _userData)
        {
            if (!ModelState.IsValid)
                return View(_userData);

            try
            {
                var response = await _apiService.PostAsync<LoginRequest, UsaerInformation>(_endpoint + "/Login", _userData);

                // Create claims list
                var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, response.Username),
            new Claim(ClaimTypes.NameIdentifier, response.UserId.ToString()),
            new Claim(ClaimTypes.Role, response.RoleName), // <-- Role claim
            new Claim("RoleId", response.RoleId.ToString()),
            new Claim("ZoneId", response.ZoneId.ToString()),
            new Claim("PoliceStationId", response.PoliceStationId.ToString()),
            new Claim("HeadquarterId", response.HeadquarterId.ToString())
        };

                // Create identity and principal
                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = true, // Stay logged in across browser sessions
                    ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8)
                };

                // Sign in user
                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(claimsIdentity),
                    authProperties
                );

                // Still store session values if needed
                HttpContext.Session.SetString("JWToken", response.Token);
                HttpContext.Session.SetString("Username", response.Username);
                HttpContext.Session.SetString("userid", response.UserId.ToString());
                HttpContext.Session.SetInt32("RoleId", response.RoleId);
                HttpContext.Session.SetString("RoleName", response.RoleName);
                      HttpContext.Session.SetString("ZoneId", response.ZoneId.ToString());
                HttpContext.Session.SetString("PoliceStationId", response.PoliceStationId.ToString());
                    HttpContext.Session.SetString("Headquerter", response.HeadquarterId.ToString());
                return RedirectToAction("Dashboard", "Home");
            }
            catch (HttpRequestException ex)
            {
                ModelState.AddModelError("", "Login failed: " + ex.Message);
                return View(_userData);
            }
        }
        //public async Task<IActionResult> Login(LoginRequest _userData)
        //{
        //    if (!ModelState.IsValid)
        //        return View(_userData);

        //    try
        //    {
        //        var response = await _apiService.PostAsync<LoginRequest, UsaerInformation>(_endpoint + "/Login", _userData);

        //        // Save token to session or cookie
        //        HttpContext.Session.SetString("JWToken", response.Token);
        //        HttpContext.Session.SetString("Username", response.Username);
        //        HttpContext.Session.SetString("userid", response.UserId.ToString());
        //        HttpContext.Session.SetInt32("RoleId", response.RoleId);
        //        HttpContext.Session.SetString("RoleName", response.RoleName);
        //        HttpContext.Session.SetString("ZoneId", response.ZoneId.ToString());
        //        HttpContext.Session.SetString("PoliceStationId", response.PoliceStationId.ToString());
        //        HttpContext.Session.SetString("Headquerter", response.HeadquarterId.ToString());
        //        return RedirectToAction("Dashboard", "Home");
        //    }
        //    catch (HttpRequestException ex)
        //    {
        //        ModelState.AddModelError("", "Login failed: " + ex.Message);
        //        return View(_userData);
        //    }
        //}
        [HttpGet]
        public async Task<IActionResult> Logout()
        {

            var logoutSuccess = await _apiService.LogoutAsync(_endpoint + "/Logout");


            _httpContextAccessor.HttpContext.Session.Clear();

            if (logoutSuccess)
            {
                TempData["LogoutMessage"] = "You have been successfully logged out.";
            }
            else
            {
                TempData["LogoutMessage"] = "Logout failed or session expired.";
            }

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> Details(string selectedUsername)
        {
            if (string.IsNullOrEmpty(selectedUsername))
            {
                return NotFound();
            }

            // 📌 User info fetch
            var user = await _context.TblUserMasters
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Username == selectedUsername);

            if (user == null)
            {
                return NotFound();
            }

            var headName = await _context.TblHeadquarters
                .Where(x => x.HeadquarterId == user.HeadquarterId)
                .Select(x => x.HeadquarterName)
                .FirstOrDefaultAsync();

            var zoneName = await _context.TblZoneMasters
                .Where(x => x.ZoneId == user.ZoneId)
                .Select(x => x.ZoneName)
                .FirstOrDefaultAsync();

            var policeStationName = await _context.TblPoliceStationRegistrations
                .Where(x => x.PoliceStationId == user.PoliceStationId)
                .Select(x => x.StationName)
                .FirstOrDefaultAsync();

            // 📌 Current date
            var today = DateTime.Today;

            // All challans for today
            var todayChallans = await _context.TblVehicleChallanLists
                .Where(c => c.CreatedDate.Date == today)
                .ToListAsync();

            var totalTodayCount = todayChallans.Count;
            var totalTodayAmount = todayChallans.Sum(c => c.Amount ?? 0);

            // User's challans today
            var userChallansToday = todayChallans
                .Where(c => c.CreatedBy == selectedUsername)
                .ToList();

            var userTodayCount = userChallansToday.Count;
            var userTodayAmount = userChallansToday.Sum(c => c.Amount ?? 0);

            // InvoiceType: Challan
            var challanTypeCount = todayChallans.Count(c => c.InvoiceType != null &&
                c.InvoiceType.Equals("Challan", StringComparison.OrdinalIgnoreCase));
            var challanTypeAmount = todayChallans
                .Where(c => c.InvoiceType != null && c.InvoiceType.Equals("Challan", StringComparison.OrdinalIgnoreCase))
                .Sum(c => c.Amount ?? 0);

            // InvoiceType: Receipt
            var receiptTypeCount = todayChallans.Count(c => c.InvoiceType != null &&
                c.InvoiceType.Equals("Receipt", StringComparison.OrdinalIgnoreCase));
            var receiptTypeAmount = todayChallans
                .Where(c => c.InvoiceType != null && c.InvoiceType.Equals("Receipt", StringComparison.OrdinalIgnoreCase))
                .Sum(c => c.Amount ?? 0);

            // 📌 All-time challans for the user
            var userAllTimeChallans = await _context.TblVehicleChallanLists
                .Where(c => c.CreatedBy == selectedUsername)
                .ToListAsync();

            var userAllTimeCount = userAllTimeChallans.Count;
            var userAllTimeAmount = userAllTimeChallans.Sum(c => c.Amount ?? 0);

            // 📌 Combine final data
            var retdata = new
            {
                UserInfo = new
                {
                    UserId = user.UserId,
                    user.Username,
                    user.Name,
                    user.MobileNo,
                    user.EmailId,
                    user.Address,
                    user.IsActive,
                    user.HeadquarterId,
                    Headquarter = headName,
                    user.ZoneId,
                    Zone = zoneName,
                    user.PoliceStationId,
                    PoliceStation = policeStationName
                },
                ChallanSummary = new
                {
                    TodayTotalCount = totalTodayCount,
                    TodayTotalAmount = totalTodayAmount,

                    UserTodayCount = userTodayCount,
                    UserTodayAmount = userTodayAmount,

                    ChallanCount = challanTypeCount,
                    ChallanAmount = challanTypeAmount,

                    ReceiptCount = receiptTypeCount,
                    ReceiptAmount = receiptTypeAmount,

                    // ✅ New fields for all-time summary
                    UserAllTimeCount = userAllTimeCount,
                    UserAllTimeAmount = userAllTimeAmount
                }
            };

            return Json(retdata);
        }


        [HttpGet]
        public JsonResult SuggestUsers(string term)
        {
            var results = _context.TblUserMasters
                .Where(u => u.Name.Contains(term) || u.Username.Contains(term))
                .Select(u => new
                {
                    label = u.Name,          // for display
                    value = u.UserId,        // for redirect or further use
                    username = u.Username,   // 👈 needed in frontend
                    email = u.EmailId,
                    mobile = u.MobileNo
                })
                .Take(10)
                .ToList();

            return Json(results);
        }




        private List<MenuPermissionDto> BuildMenuTree(List<MenuPermissionDto> flatList)
        {
            var lookup = flatList.ToLookup(x => x.ParentId);
            List<MenuPermissionDto> Build(int? parentId) =>
                lookup[parentId].Select(menu =>
                {
                    menu.Children = Build(menu.MenuId);
                    return menu;
                }).ToList();

            return Build(null); // null is root (no parent)
        }

        [HttpGet]
        public IActionResult GetMenuPermissionsByRole(int roleId)
        {
            var permissions = _context.TblMenuPerms
                .Where(p => p.RoleId == roleId && p.IsActive == true)
                .Select(p => new
                {
                    menuId = p.MenuId,
                    readPerm = p.CanRead,
                    writePerm = p.CanWrite,
                    updatePerm = false, // add field if needed
                    deletePerm = p.CanDelete
                }).ToList();

            return Json(permissions);
        }



        private void AddMenuWithChildren(MenuPermissionDto menu, int roleId)
        {
            _context.TblMenuPerms.Add(new TblMenuPerm
            {
                RoleId = roleId,
                MenuId = menu.MenuId,
                CanRead = menu.CanRead,
                CanWrite = menu.CanWrite,
                CanDelete = menu.CanDelete,
                IsActive = true,
                CreatedDate = DateTime.Now,
                CreatedBy = User.Identity?.Name ?? "admin"
            });

            // Recursively add children
            if (menu.Children != null && menu.Children.Any())
            {
                foreach (var child in menu.Children)
                {
                    AddMenuWithChildren(child, roleId);
                }
            }
        }
        [HttpGet]
        public IActionResult MenuAsign()
        {
            var allMenus = _context.TblPopupMenus
                .Where(m => m.IsActive == true)
                .Select(m => new MenuPermissionDto
                {
                    MenuId = m.MenuId,
                    MenuName = m.MenuName,
                    ParentId = m.ParentId
                }).ToList();

            var viewModel = new AssignMenuPermissionViewModel
            {
                Roles = _context.TblRoleMasters
                                .Where(r => r.IsActive == true)
                                .Select(r => new SelectListItem
                                {
                                    Value = r.RoleId.ToString(),
                                    Text = r.RoleName
                                }).ToList(),
                MenuPermissions = BuildMenuTree(allMenus)
            };

            return View(viewModel);
        }

        public IActionResult Privacy()
        {
            return View();
        }
        [HttpPost]
        public IActionResult MenuAsign(AssignMenuPermissionViewModel model)
        {
            var roleId = int.Parse(model.SelectedRole ?? "0");

            // Remove old permissions
            var existing = _context.TblMenuPerms.Where(p => p.RoleId == roleId);
            _context.TblMenuPerms.RemoveRange(existing);

            // Add all new permissions including child menus
            foreach (var item in model.MenuPermissions)
            {
                AddMenuWithChildren(item, roleId);
            }

            _context.SaveChanges();
            TempData["Success"] = "Permissions updated!";
            return RedirectToAction("MenuAsign");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        public IActionResult UserroleMapping()
        {
            return View();
        }

        public async Task<JsonResult> GetChallanStatsall(DateTime? fromDate, DateTime? toDate)
        {
            var roleName = HttpContext.Session.GetString("RoleName");
            var userId = HttpContext.Session.GetString("userid");
            var zoneId = HttpContext.Session.GetString("ZoneId");
            var policeStationId = HttpContext.Session.GetString("PoliceStationId");
            var headquarterId = HttpContext.Session.GetString("Headquerter");

            IQueryable<TblVehicleChallanList> query = _context.TblVehicleChallanLists.AsNoTracking();

            switch (roleName)
            {
                case "Headquarter":
                    break;

                case "Zone":
                    if (int.TryParse(zoneId, out int zid))
                        query = query.Where(x => x.ZoneId == zid);
                    break;

                case "PoliceStation":
                    if (int.TryParse(policeStationId, out int psid))
                    {
                        query = _context.TblVehicleChallanLists.AsNoTracking()
                            .Join(
                                _context.TblUserMasters,
                                challan => challan.CreatedBy,
                                user => user.Username,
                                (challan, user) => new { challan, user }
                            )
                            .Where(x => x.user.PoliceStationId == psid)
                            .Select(x => x.challan);
                    }
                    break;

                case "PoliceMan":
                    query = query.Where(x => x.CreatedBy == userId);
                    break;
            }

            // ✅ Date Filter
            if (fromDate.HasValue && toDate.HasValue)
            {
                query = query.Where(x => x.CreatedDate.Date >= fromDate.Value.Date &&
                                         x.CreatedDate.Date <= toDate.Value.Date);
            }

            var total = await query.CountAsync();
            var paid = await query.CountAsync(x => x.PaymentStatus == "Paid");
            var unpaid = await query.CountAsync(x => x.PaymentStatus == "UnPaid");
            var rejected = await query.CountAsync(x => x.PaymentStatus == "REGECT");

            return Json(new
            {
                Total = total,
                Paid = paid,
                UnPaid = unpaid,
                Rejected = rejected
            });
        }

        [HttpPost]
        public async Task<IActionResult> LoadChallanDashboard(DateTime fromDate, DateTime toDate)
        {
            var data = await (
                from challan in _context.TblVehicleChallanLists
                join zone in _context.TblZoneMasters on challan.ZoneId equals zone.ZoneId
                join police in _context.TblPoliceStationRegistrations on zone.ZoneId equals police.ZoneId
                join head in _context.TblHeadquarters on zone.HeadquarterId equals head.HeadquarterId
                where challan.CreatedDate.Date >= fromDate.Date && challan.CreatedDate.Date <= toDate.Date
                select new { challan, zone, police, head }
            ).ToListAsync();

            var grouped = data
                .GroupBy(d => new { d.head.HeadquarterId, d.head.HeadquarterName })
                .Select(g => new ChallanDashboardDto
                {
                    HeadquarterId = g.Key.HeadquarterId,
                    HeadquarterName = g.Key.HeadquarterName,
                    Zones = g.GroupBy(z => new { z.zone.ZoneId, z.zone.ZoneName })
                        .Select(zg => new ZoneDto
                        {
                            ZoneId = zg.Key.ZoneId,
                            ZoneName = zg.Key.ZoneName,
                            PoliceStations = zg.GroupBy(p => new { p.police.PoliceStationId, p.police.StationName })
                                .Select(pg => new PoliceStationDto
                                {
                                    PoliceStationId = pg.Key.PoliceStationId,
                                    StationName = pg.Key.StationName,
                                    Challans = pg.Select(c => new VehicleChallanDto
                                    {
                                        Sno = c.challan.Sno,
                                        ChallanNo = c.challan.ChallanNo,
                                        ViolatorName = c.challan.ViolatorName,
                                        VehicleNo = c.challan.VehicleNo,
                                        Amount = c.challan.Amount,
                                        CreatedDate = c.challan.CreatedDate
                                    }).ToList()
                                }).ToList()
                        }).ToList()
                }).ToList();

            return Json(grouped);
        }


        [HttpGet]
        public async Task<IActionResult> GetZoneWiseChallanStatusChart(DateTime? fromDate, DateTime? toDate)
        {
            var roleName = HttpContext.Session.GetString("RoleName");
            var userId = HttpContext.Session.GetString("userid");
            var zoneId = HttpContext.Session.GetString("ZoneId");
            var policeStationId = HttpContext.Session.GetString("PoliceStationId");

            var query = _context.TblVehicleChallanLists
                .AsNoTracking()
                .AsQueryable();

            // 🔎 Apply date filters
            if (fromDate.HasValue)
                query = query.Where(x => x.CreatedDate.Date >= fromDate.Value.Date);

            if (toDate.HasValue)
                query = query.Where(x => x.CreatedDate.Date <= toDate.Value.Date);

            // 🔐 Apply role-based filters
            switch (roleName)
            {
                case "Headquarter":
                    // No filter needed
                    break;

                case "Zone":
                    if (int.TryParse(zoneId, out int zid))
                        query = query.Where(x => x.ZoneId == zid);
                    break;

                case "PoliceStation":
                    if (int.TryParse(policeStationId, out int psid))
                    {
                        query = query
                            .Join(_context.TblUserMasters,
                                  challan => challan.CreatedBy,
                                  user => user.Username,
                                  (challan, user) => new { challan, user })
                            .Where(x => x.user.PoliceStationId == psid)
                            .Select(x => x.challan);
                    }
                    break;

                case "PoliceMan":
                    query = query.Where(x => x.CreatedBy == userId);
                    break;
            }

            // 🔄 Join and group by ZoneName
            var data = await (
                from challan in query
                join zone in _context.TblZoneMasters on challan.ZoneId equals zone.ZoneId
                group challan by zone.ZoneName into g
                select new ZoneChallanStatusChartDto
                {
                    ZoneName = g.Key,
                    PaidCount = g.Count(x => x.PaymentStatus == "Paid"),
                    UnpaidCount = g.Count(x => x.PaymentStatus == "UnPaid"),
                    RejectedCount = g.Count(x => x.PaymentStatus == "REGECT")
                }
            ).ToListAsync();

            return Json(data);
        }

        [HttpGet]
        public async Task<JsonResult> GetZoneWiseChallanPieChart(DateTime? fromDate, DateTime? toDate, string role = "All")
        {
            var data = _context.TblVehicleChallanLists
                .Join(_context.TblZoneMasters,
                      challan => challan.ZoneId,
                      zone => zone.ZoneId,
                      (challan, zone) => new { challan, zone })
                .Join(_context.TblUserMasters,
                      cz => cz.challan.CreatedBy,
                      user => user.Username,
                      (cz, user) => new { cz.challan, cz.zone, user });

            // Filter by date range if provided
            if (fromDate.HasValue && toDate.HasValue)
            {
                data = data.Where(x =>
                    x.challan.CreatedDate.Date >= fromDate.Value.Date &&
                    x.challan.CreatedDate.Date <= toDate.Value.Date);
            }



            var result = await data
                .GroupBy(x => x.zone.ZoneName)
                .Select(g => new ZoneChallanStatusChartDto
                {
                    ZoneName = g.Key,
                    PaidCount = g.Count(c => c.challan.PaymentStatus.ToLower() == "paid"),
                    UnpaidCount = g.Count(c => c.challan.PaymentStatus.ToLower() == "unpaid"),
                    RejectedCount = g.Count(c => c.challan.PaymentStatus.ToLower() == "regect")
                })
                .ToListAsync();

            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> UserOwnCollection()
        {
            var selectedUsername = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(selectedUsername))
            {
                return NotFound();
            }

            // 📌 User info fetch
            var user = await _context.TblUserMasters
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Username == selectedUsername);

            if (user == null)
            {
                return NotFound();
            }

            var headName = await _context.TblHeadquarters
                .Where(x => x.HeadquarterId == user.HeadquarterId)
                .Select(x => x.HeadquarterName)
                .FirstOrDefaultAsync();

            var zoneName = await _context.TblZoneMasters
                .Where(x => x.ZoneId == user.ZoneId)
                .Select(x => x.ZoneName)
                .FirstOrDefaultAsync();

            var policeStationName = await _context.TblPoliceStationRegistrations
                .Where(x => x.PoliceStationId == user.PoliceStationId)
                .Select(x => x.StationName)
                .FirstOrDefaultAsync();

            // 📌 Current date
            var today = DateTime.Today;

            var todayChallans = await _context.TblVehicleChallanLists
                .Where(c => c.CreatedDate.Date == today)
                .ToListAsync();

            var totalTodayCount = todayChallans.Count;
            var totalTodayAmount = todayChallans.Sum(c => c.Amount ?? 0);

            var userChallansToday = todayChallans
                .Where(c => c.CreatedBy == selectedUsername)
                .ToList();

            var userTodayCount = userChallansToday.Count;
            var userTodayAmount = userChallansToday.Sum(c => c.Amount ?? 0);

            var challanTypeCount = todayChallans.Count(c => c.InvoiceType != null &&
                c.InvoiceType.Equals("Challan", StringComparison.OrdinalIgnoreCase));
            var challanTypeAmount = todayChallans
                .Where(c => c.InvoiceType != null && c.InvoiceType.Equals("Challan", StringComparison.OrdinalIgnoreCase))
                .Sum(c => c.Amount ?? 0);

            var receiptTypeCount = todayChallans.Count(c => c.InvoiceType != null &&
                c.InvoiceType.Equals("Receipt", StringComparison.OrdinalIgnoreCase));
            var receiptTypeAmount = todayChallans
                .Where(c => c.InvoiceType != null && c.InvoiceType.Equals("Receipt", StringComparison.OrdinalIgnoreCase))
                .Sum(c => c.Amount ?? 0);

            var userAllTimeChallans = await _context.TblVehicleChallanLists
                .Where(c => c.CreatedBy == selectedUsername)
                .ToListAsync();

            var userAllTimeCount = userAllTimeChallans.Count;
            var userAllTimeAmount = userAllTimeChallans.Sum(c => c.Amount ?? 0);

            // ✅ Pass data to view using ViewModel
            var viewModel = new UserOwnCollectionViewModel
            {
                UserId = user.UserId,
                Username = user.Username,
                Name = user.Name,
                MobileNo = user.MobileNo,
                EmailId = user.EmailId,
                Address = user.Address,

                Headquarter = headName,
                Zone = zoneName,
                PoliceStation = policeStationName,

                TodayTotalCount = totalTodayCount,
                TodayTotalAmount = totalTodayAmount,
                UserTodayCount = userTodayCount,
                UserTodayAmount = userTodayAmount,
                ChallanCount = challanTypeCount,
                ChallanAmount = challanTypeAmount,
                ReceiptCount = receiptTypeCount,
                ReceiptAmount = receiptTypeAmount,
                UserAllTimeCount = userAllTimeCount,
                UserAllTimeAmount = userAllTimeAmount
            };

            return View(viewModel);
        }

        public async Task<JsonResult> GetChallanStatsallCurrentDate()
        {
            var roleName = HttpContext.Session.GetString("RoleName");
            var userId = HttpContext.Session.GetString("userid");
            var zoneId = HttpContext.Session.GetString("ZoneId");
            var policeStationId = HttpContext.Session.GetString("PoliceStationId");
            var headquarterId = HttpContext.Session.GetString("Headquerter");

            IQueryable<TblVehicleChallanList> query = _context.TblVehicleChallanLists.AsNoTracking();

            // ✅ Role-based filter
            switch (roleName)
            {
                case "Headquarter":
                    break;

                case "Zone":
                    if (int.TryParse(zoneId, out int zid))
                        query = query.Where(x => x.ZoneId == zid);
                    break;

                case "PoliceStation":
                    if (int.TryParse(policeStationId, out int psid))
                    {
                        query = _context.TblVehicleChallanLists.AsNoTracking()
                            .Join(
                                _context.TblUserMasters,
                                challan => challan.CreatedBy,
                                user => user.Username,
                                (challan, user) => new { challan, user }
                            )
                            .Where(x => x.user.PoliceStationId == psid)
                            .Select(x => x.challan);
                    }
                    break;

                case "PoliceMan":
                    query = query.Where(x => x.CreatedBy == userId);
                    break;
            }

            // ✅ Filter for only today's data
            var today = DateTime.Today;
            query = query.Where(x => x.CreatedDate.Date == today);

            // ✅ Stats
            var total = await query.CountAsync();
            var paid = await query.CountAsync(x => x.PaymentStatus == "Paid");
            var unpaid = await query.CountAsync(x => x.PaymentStatus == "UnPaid");
            var rejected = await query.CountAsync(x => x.PaymentStatus == "REGECT");

            return Json(new
            {
                Total = total,
                Paid = paid,
                UnPaid = unpaid,
                Rejected = rejected
            });
        }

        //perfect 

        [HttpGet]
        public async Task<JsonResult> GetChartDataLogin(DateTime? fromDate, DateTime? toDate)
        {
            var roleName = HttpContext.Session.GetString("RoleName");
            var userId = HttpContext.Session.GetString("userid");
            var zoneId = HttpContext.Session.GetString("ZoneId");
            var policeStationId = HttpContext.Session.GetString("PoliceStationId");

            IQueryable<TblVehicleChallanList> query = _context.TblVehicleChallanLists.AsNoTracking();

            // 🔐 Role-based filtering
            switch (roleName)
            {
                case "Zone":
                    if (int.TryParse(zoneId, out int zid))
                        query = query.Where(x => x.ZoneId == zid);
                    break;

                case "PoliceStation":
                    if (int.TryParse(policeStationId, out int psid))
                    {
                        query = _context.TblVehicleChallanLists
                            .Join(
                                _context.TblUserMasters,
                                challan => challan.CreatedBy,
                                user => user.Username,
                                (challan, user) => new { challan, user }
                            )
                            .Where(x => x.user.PoliceStationId == psid)
                            .Select(x => x.challan);
                    }
                    break;

                case "PoliceMan":
                    query = query.Where(x => x.CreatedBy == userId);
                    break;

                    // Headquarter: no filtering needed
            }

            // 📅 Apply date filter
            if (fromDate.HasValue && toDate.HasValue)
            {
                query = query.Where(x => x.CreatedDate.Date >= fromDate.Value.Date &&
                                         x.CreatedDate.Date <= toDate.Value.Date);
            }

            // 📊 Group by date and zone
            var raw = await query
                .GroupBy(c => new { Date = c.CreatedDate.Date, c.ZoneId })
                .Select(g => new
                {
                    date = g.Key.Date.ToString("yyyy-MM-dd"),
                    zoneId = g.Key.ZoneId,
                    count = g.Count()
                })
                .ToListAsync();

            // 🗓️ Get last 10 dates only (after filter)
            var last10Dates = raw
                .Select(x => x.date)
                .Distinct()
                .OrderBy(x => DateTime.Parse(x))
                .TakeLast(10)
                .ToList();

            var filtered = raw.Where(x => last10Dates.Contains(x.date)).ToList();

            return Json(filtered);
        }
    }
}
