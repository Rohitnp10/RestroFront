namespace RestroFront.Models.DTOs.Common;

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = null!;
    public string Error { get; set; }
    public T? Data { get; set; }
}
