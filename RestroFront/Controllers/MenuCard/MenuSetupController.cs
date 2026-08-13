using Microsoft.AspNetCore.Mvc;
using RestaurantManagementSystem.Web.Common;
using RestaurantManagementSystem.Web.Services;
using RestroFront.Helpers; // IRazorViewToStringRenderer, IPdfService, IApiClientService

namespace RestaurantManagementSystem.Web.Controllers
{
    public partial class MenuSetupController : Controller
    {
        private readonly IRazorViewToStringRenderer _viewRenderer;
        private readonly IPdfService _pdfService;
        private readonly IExcelExportService _excelExportService;
        private readonly IMenuService _menuService;

        public MenuSetupController(IRazorViewToStringRenderer viewRenderer, IPdfService pdfService, IExcelExportService excelExportService, IMenuService menuService)
        {
            _viewRenderer = viewRenderer;
            _pdfService = pdfService;
            _excelExportService = excelExportService;
            _menuService = menuService;
        }

        // constructor merges with your existing one — add these three dependencies
        [Permission(Permissions.MenuCard.View)]

        [HttpGet]
        [Route("MenuCard/Get")]
        public async Task<IActionResult> GetMenuCard(int branchId)
        {
            try
            {
                var data = await _menuService.GetMenuCardAsync(branchId);
                return Json(new { success = true, data });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [Permission(Permissions.MenuCard.Download)]

        [HttpGet]
        [Route("Menu-Card/Print-Pdf")]
        public async Task<IActionResult> MenuCardPrintPdf(int branchId)
        {
            var model = await _menuService.GetMenuCardAsync(branchId);
            //var html = await _viewRenderer.RenderViewToStringAsync("/Views/MenuSetup/_PrintMenuCardPdf.cshtml", model);
            var html = await _viewRenderer.RenderViewToStringAsync("/Views/Reports/_PrintMenuCardPdf.cshtml", model);
            var pdfBytes = _pdfService.ConvertHtmlToPdf(html, "Menu Card");
            return File(pdfBytes, "application/pdf", $"MenuCard_{DateTime.Now:yyyyMMdd}.pdf");
        }
    }
}