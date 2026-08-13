using RestaurantManagementSystem.Application.DTOs.MaterializedViewMigrationData;
using RestroFront.Models.DTOs.YearClose;

namespace RestroFront.Interfaces.YearClose;

public interface IFiscalYearService
{
    Task<FiscalYearRolloverCheckDto?> CheckFiscalYearRolloverAsync(
            int branchId, string currentFiscalYear, string? overrideToken = null);
    Task<bool> ApplyFiscalYearRolloverAsync(
        int branchId, string newFiscalYear, string modifiedBy, string? overrideToken = null);

    Task<List<MaterializedViewMigrationDataDto>> GetAllMaterializedViewMigrationDataAsync();

    Task<ExcelImportResultDto?> ImportMaterializedViewMigrationDataAsync(IFormFile file);
}