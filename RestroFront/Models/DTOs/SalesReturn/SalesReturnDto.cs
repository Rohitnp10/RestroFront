using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace RestaurantManagementSystem.Domain.Entities.SalesReturn;

public class SalesReturnDto
{
    [Key]
    public int SalesReturnId { get; set; }
    public int BillId { get; set; }
    public int OrdersId { get; set; }
    public string? BillNo { get; set; }

    public DateTime SalesReturnDate { get; set; } = DateTime.Now;
    public string? remarks { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal ReturnTotalAmount { get; set; }
    public string FiscalYear { get; set; }
    public string NepaliDate { get; set; }
    public ICollection<SalesReturnDetailDto> SalesReturnDetail { get; set; } = new List<SalesReturnDetailDto>();

    public decimal TotalVat { get; set; }
    public decimal TaxableAmount { get; set; }
    public bool isIrdSync { get; set; } = false;
    public DateTime? IrdSyncDate { get; set; }
    public string? IrdSyncMessage { get; set; }


    //BaseEntity Properties
    public int BranchId { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public string? CreatedBy { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public DateTime? DeletedDate { get; set; }
    public string? ModifiedBy { get; set; }
    public string? DeleteBy { get; set; }
    public string? UserId { get; set; }
    public string? Mode { get; set; }
    public string? PanNo { get; set; }



}


public class SalesReturnSummaryDto
{
    public int TotalCount { get; set; }
    public decimal TotalReturnAmount { get; set; }
    public decimal TotalTaxableAmount { get; set; }
    public decimal TotalVatAmount { get; set; }
    public int SyncedCount { get; set; }
    public int PendingSyncCount { get; set; }
}

// Input filter — used by repository + query, kept separate from the MediatR query
// so the repository never depends on MediatR types.
public class SalesReturnFilterDto
{
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public int? BranchId { get; set; }
    public int? UserId { get; set; }
    public bool? IsIrdSync { get; set; }
    public int? BillId { get; set; }
    public string? BillNo { get; set; }
    public string? SalesReturnNumber { get; set; }
    public string? CreatedBy { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 500;
}

// Combined result returned by the repository (both SP result sets together)
public class SalesReturnListResultDto
{
    public List<SalesReturnDto> SalesReturns { get; set; } = new();
    public SalesReturnSummaryDto Summary { get; set; } = new();
}

// View model consumed by Index.cshtml — carries data + the filter values
// needed to re-populate the form after a GET reload.
public class SalesReturnListViewModel
{
    public List<SalesReturnDto> SalesReturns { get; set; } = new();
    public SalesReturnSummaryDto Summary { get; set; } = new();

    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public int? BranchId { get; set; }
    public int? UserId { get; set; }
    public bool? IsIrdSync { get; set; }
    public string? BillNo { get; set; }
    public string? SalesReturnNumber { get; set; }
}

