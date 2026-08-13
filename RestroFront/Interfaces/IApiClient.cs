using RestroFront.Models.DTOs.Common;

namespace RestroFront.Interfaces;

public interface IApiClient
{
    Task<T> GetAsync<T>(string url);
    Task<T> PostAsync<T>(string url, object data);

    Task<ApiResponse<T>>PostMultipartAsync<T>(string url,MultipartFormDataContent content);

    Task<T?> GetAsync<T>(string endpoint, string overrideToken);
    Task<T?> PostAsync<T>(string endpoint, object body, string overrideToken);
}