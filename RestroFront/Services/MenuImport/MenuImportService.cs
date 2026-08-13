using RestroFront.Interfaces;
using RestroFront.Models.DTOs.Common;
using System.Net.Http.Json;


namespace RestaurantManagementSystem.Web.Services.MenuImport;


public class MenuImportService
    : IMenuImportService
{

    private readonly IApiClient _apiClient;


    public MenuImportService(
        IApiClient apiClient)
    {
        _apiClient = apiClient;
    }



    public async Task<ApiResponse<ImportMenuExcelResponse>> ImportExcelAsync(IFormFile file)
    {


        using var form =
            new MultipartFormDataContent();


        using var stream =
            file.OpenReadStream();


        var fileContent =
            new StreamContent(stream);


        fileContent.Headers.ContentType =
            new System.Net.Http.Headers.MediaTypeHeaderValue(
                file.ContentType);



        form.Add(
            fileContent,
            "file",
            file.FileName);



        var response =
            await _apiClient
            .PostMultipartAsync
            <ImportMenuExcelResponse>
            (
                "MenuImports/import",
                form
            );


        return response;
    }
}