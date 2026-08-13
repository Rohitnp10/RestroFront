using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Reporting.NETCore;
using RestaurantManagementSystem.Web.Common;
using RestaurantManagementSystem.Web.Helpers;
using RestroFront.Helpers;
using RestroFront.Interfaces.Setup;
using RestroFront.Models;
using RestroFront.Models.DTOs.Bill;
using System.Diagnostics;

namespace RestroFront.Controllers
{
    [Authorize]

    public class BillReportController : Controller
    {
        private readonly IBillDetailPrintService _billService;
        private readonly ILogger<BillReportController> _logger;
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly ICompanyService _companyService;
        private readonly IBillPrintHistoryService _billPrintHistoryService;
        private readonly IPrintJobService _printJobService;
        private readonly IBillService _billServiceRepo;



        public BillReportController(IBillDetailPrintService billService, ILogger<BillReportController> logger, IHttpContextAccessor contextAccessor, ICompanyService companyService, IBillPrintHistoryService billPrintHistoryService, IPrintJobService printJobService, IBillService billServiceRepo)
        {
            _billService = billService;
            _logger = logger;
            _contextAccessor = contextAccessor;
            _companyService = companyService;
            _billPrintHistoryService = billPrintHistoryService;
            _printJobService = printJobService;
            _billServiceRepo = billServiceRepo;
        }

        public IActionResult Index()
        {
            return View();
        }


        private async Task<byte[]> GenerateBillPdf(
    int billId,
    BillPrintInfoDto printInfo)
        {
            var companyDetails = await _companyService.GetAllAsync();
            var company = companyDetails.Items.FirstOrDefault();

            var billPrintDetails =
                await _billService.GetBillDetailsByIdAsync(billId);

            if (company == null)
                throw new Exception("Company not found.");

            if (billPrintDetails == null)
                throw new Exception("Bill not found.");

            LocalReport report = new LocalReport();

            report.ReportPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot",
                "Reports",
                "Invoice.rdlc");

            report.DataSources.Add(
                new ReportDataSource(
                    "BillPrintDetails",
                    new List<BillDetailsPrintDto>
                    {
                billPrintDetails
                    }));

            report.DataSources.Add(
                new ReportDataSource(
                    "BillItemPrintDetails",
                    billPrintDetails.Items));

            report.DataSources.Add(
                new ReportDataSource(
                    "Company",
                    new List<CompanyDto>
                    {
                company
                    }));

            report.DataSources.Add(
                new ReportDataSource(
                    "BillPrintInfo",
                    new List<BillPrintInfoDto>
                    {
                printInfo
                    }));

            return report.Render("PDF");
        }


        public async Task<IActionResult> Print(int billId)
        {
            var latest = await _billPrintHistoryService.GetLatestPrintAsync(billId);

            int printNo;
            BillPrintType printType;
            string headerText;

            if (latest == null)
            {
                printNo = 1;
                printType = BillPrintType.Original;
                headerText = "Tax Invoice";
            }
            else
            {
                printNo = latest.PrintNo + 1;
                printType = BillPrintType.Copy;
                headerText = $"COPY OF ORIGINAL #{printNo - 1}";
            }

            //await _billPrintHistoryService.CreateAsync(
            //    new BillPrintHistoryDto
            //    {
            //        BillId = billId,
            //        PrintNo = printNo,
            //        PrintType = printType,
            //        DeviceName = Environment.MachineName,
            //        IPAddress = HttpContext.Connection.RemoteIpAddress?.ToString()
            //    });

            var printInfo = new BillPrintInfoDto
            {
                PrintNo = printNo,
                PrintType = printType,
                HeaderText = headerText,
                PrintedBy = User.Identity?.Name ?? "",
                PrintedOn = DateTime.Now
            };

            var pdf =
                await GenerateBillPdf(
                    billId,
                    printInfo);

            return File(pdf, "application/pdf");
        }

        [Permission(Permissions.Reports.Bill)]
        [HttpPost("PrintBill")]
        public async Task<IActionResult> PrintBill(int billId, int orderId, int outletId)
        {
            var printJobIds = await _printJobService.PrintBillAsync(billId, orderId, outletId);
            return Json(new { success = true, data = printJobIds });
        }

        [Permission(Permissions.Orders.PrintOrder)]
        [HttpPost("ReprintOrderAsync")]
        public async Task<IActionResult> PrintOrder(int orderId)
        {
            var printJobIds = await _printJobService.ReprintOrderAsync(orderId);
            if(printJobIds.Count > 0)
            {
                return Json(new { success = true, data = printJobIds });
            }
            else
            {
                return Json(new { success = false, data = printJobIds });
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


        [Permission(Permissions.Bill.Sync)]
        [HttpPost]
        public async Task<IActionResult> SyncBill(int billId)
        {
            var result = await _billServiceRepo.SyncBillAsync(billId);

            if (result == null)
            {
                return Json(new { success = false, message = "Sync failed." });
            }

            return Json(new { success = result.Success, message = result.Message });
        }

        [Permission(Permissions.Bill.Print)]
        [HttpPost]
        public async Task<IActionResult> PrintBillFormat(int billId, int orderId, List<int> formats)
        {
            var result = await _billServiceRepo.PrintBillFormatAsync(billId, orderId, formats);

            if (result == null)
            {
                return Json(new { success = false, message = "Print failed." });
            }

            return Json(new { success = true, message = "Bill print job(s) queued.", printJobIds = result.PrintJobIds });
        }



    }
}
