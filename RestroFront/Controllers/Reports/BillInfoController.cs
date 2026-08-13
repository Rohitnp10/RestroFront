using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Reporting.NETCore;
using RestaurantManagementSystem.Web.Common;
using RestaurantManagementSystem.Web.Helpers;
using RestaurantManagementSystem.Web.Services.Implementations;
using RestroFront.Helpers;
using RestroFront.Interfaces.Setup;
using RestroFront.Models;
using System.Diagnostics;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace RestroFront.Controllers
{
    [Authorize]

    public class BillInfoController : Controller
    {
        private readonly ILogger<BillInfoController> _logger;
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly IBillInfoService _BillInfoService;
        private readonly MVCDropdownHelper _mVCDropdownHelper;
        public BillInfoController(ILogger<BillInfoController> logger, IHttpContextAccessor contextAccessor, IBillInfoService BillInfoService, MVCDropdownHelper mVCDropdownHelper)
        {
            _logger = logger;
            _contextAccessor = contextAccessor;
            _BillInfoService = BillInfoService;
            _mVCDropdownHelper = mVCDropdownHelper;
        }

        [Permission(Permissions.Reports.Bill)]
        [Route("Bill-Report")]
        public async Task<IActionResult> BillInfo(
     DateTime? fromDate,
     DateTime? toDate,
     int? billId,
     string? UserId,
          string? BillNo,
     int? IsIrdSync)
        {
            try
            {
                var model = new BillInfoViewModel
                {
                    FromDate = fromDate ?? DateTime.Today,
                    ToDate = toDate ?? DateTime.Today,
                    BillId = billId,
                    UserId = UserId,
                    BillNo = BillNo,
                    IsIrdSync = IsIrdSync
                };
                if (billId == 0)
                {
                    billId = null;
                }

                model.Bill = await _BillInfoService.GetBillInfoAsync(
                    model.FromDate,
                    model.ToDate,
                    model.BillId, UserId,
                    model.BillNo,model.IsIrdSync);

                ViewBag.Members = await _mVCDropdownHelper.GetStaffDropdownAsync(null, true);
                return View(model);
            }
            catch
            {
                throw;
            }
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [Route("Get-Bill-Details-By-BillId")]
        public async Task<IActionResult> GetBillDetailsByBillId(int BillId, DateTime? fromDate,
     DateTime? toDate, string? UserId)
        {
            try
            {
                var model = new BillInfoViewModel
                {
                    FromDate = fromDate ?? DateTime.Today,
                    ToDate = toDate ?? DateTime.Today,
                    BillId = BillId,
                    UserId = UserId
                };

                model.Bill = await _BillInfoService.GetBillInfoAsync(
                    model.FromDate,
                    model.ToDate,
                    model.BillId,
                    model.UserId);

                return Json(new { success = true, data = model.Bill });
            }
            catch (Exception)
            {

                throw;
            }
        }

    }


}
