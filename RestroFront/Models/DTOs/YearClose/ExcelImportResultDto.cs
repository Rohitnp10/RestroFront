namespace RestaurantManagementSystem.Application.DTOs.MaterializedViewMigrationData;

public class ExcelImportResultDto
{
    public int TotalRows { get; set; }
    public int SuccessCount { get; set; }
    public int SkippedRows { get; set; }
    public List<string> Errors { get; set; } = new();
}