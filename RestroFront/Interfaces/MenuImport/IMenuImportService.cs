
using RestroFront.Models.DTOs.Common;

public interface IMenuImportService
{

    Task<ApiResponse<ImportMenuExcelResponse>>
           ImportExcelAsync(IFormFile file);

}