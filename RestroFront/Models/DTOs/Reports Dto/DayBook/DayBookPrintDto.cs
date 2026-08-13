namespace RestroFront.Models
{
    public class DayBookPrintDto
    {
        public DateTime ReportDate { get; set; }
        public string NepaliDate { get; set; } = "";
        public string BranchName { get; set; } = "";

        public decimal OpeningBalance { get; set; }
        public decimal TotalCashIn { get; set; }
        public decimal TotalCashOut { get; set; }
        public decimal TotalCreditPay { get; set; }
        public decimal ClosingBalance { get; set; }

        public List<DayBookDetailDto> Details { get; set; } = new();
    }

    public class DayBookDetailDto
    {
        public DateTime TxnDate { get; set; }
        public string Particulars { get; set; } = "";
        public string RefNo { get; set; } = "";
        public decimal CashIn { get; set; }
        public decimal CashOut { get; set; }
        public decimal CreditPay { get; set; }
    }
}
