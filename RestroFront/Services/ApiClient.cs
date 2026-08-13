using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Helpers;
using RestroFront.Interfaces;
using RestroFront.Models.DTOs.Common;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace RestroFront.Services;

public class ApiClient : IApiClient
{
    private readonly HttpClient _httpClient;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private static readonly SemaphoreSlim _refreshLock = new(1, 1);

    public ApiClient(HttpClient httpClient, IHttpContextAccessor httpContextAccessor)
    {
        _httpClient = httpClient;
        _httpContextAccessor = httpContextAccessor;
    }

    //private void AddJwtToken()
    //{
    //    try
    //    {
    //        // var token = _httpContextAccessor.HttpContext?
    //        //.Session.GetString("AccessToken");
    //        var token = CookieHelper.GetAccessToken(_httpContextAccessor.HttpContext!.Request);

    //        if (!string.IsNullOrEmpty(token))
    //        {
    //            //_httpClient.DefaultRequestHeaders.Authorization =
    //            //    new AuthenticationHeaderValue("Bearer", token);
    //            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    //        }
    //    }
    //    catch (Exception)
    //    {

    //        throw;
    //    }
    //}

    private void AddJwtToken()
    {
        var token =
            CookieHelper.GetAccessToken(
                _httpContextAccessor.HttpContext!.Request);

        _httpClient.DefaultRequestHeaders.Authorization = null;

        if (!string.IsNullOrWhiteSpace(token))
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    token);
        }
    }

    public async Task<T> GetAsync<T>(string url)
    {
        try
        {
            AddJwtToken();

            var response = await _httpClient.GetAsync(url);

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                var refreshed =
                    await RefreshTokenAsync();

                if (refreshed)
                {
                    AddJwtToken();

                    response =
                        await _httpClient.GetAsync(url);
                }
            }

            var content = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<T>(content,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
        }
        catch (Exception)
        {

            throw;
        }
    }

    public async Task<T> PostAsync<T>(string url, object data)
    {
        try
        {
            AddJwtToken();

            var json = JsonSerializer.Serialize(data);
            Console.WriteLine(json);
            var response = await _httpClient.PostAsync(url,
                new StringContent(json, Encoding.UTF8, "application/json"));

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                var refreshed = await RefreshTokenAsync();

                if (refreshed)
                {
                    AddJwtToken();

                    response = await _httpClient.PostAsync(
                        url,
                        new StringContent(
                            json,
                            Encoding.UTF8,
                            "application/json"));
                }
            }

            var content = await response.Content.ReadAsStringAsync();

            Console.WriteLine($"Status Code: {response.StatusCode}");
            Console.WriteLine($"Response: {content}");
            if (!response.IsSuccessStatusCode)
            {
                string message = "Something went wrong.";

                try
                {
                    var apiResponse = JsonSerializer.Deserialize<ApiResponse<object>>(
                        content,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });

                    // Prefer the detailed error, fall back to message
                    if (!string.IsNullOrWhiteSpace(apiResponse?.Error))
                    {
                        message = apiResponse.Error;
                    }
                    else if (!string.IsNullOrWhiteSpace(apiResponse?.Message))
                    {
                        message = apiResponse.Message;
                    }
                }
                catch
                {
                    // Ignore JSON parsing errors
                }

                throw new Exception(message);
            }

            return JsonSerializer.Deserialize<T>(content,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
        }
        catch (Exception)
        {

            throw;
        }
    }


    public async Task<ApiResponse<T>> PostMultipartAsync<T>(
    string url,
    MultipartFormDataContent content)
    {
        try
        {

            AddJwtToken();


            var response =
                await _httpClient.PostAsync(url, content);

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                var refreshed =
                    await RefreshTokenAsync();

                if (refreshed)
                {
                    AddJwtToken();

                    response =
                        await _httpClient.PostAsync(url, content);
                }
            }


            var result =
                await response.Content
                .ReadFromJsonAsync<ApiResponse<T>>();


            return result!;

        }
        catch (Exception)
        {
            throw;
        }
    }


    private async Task<bool> RefreshTokenAsync()
    {
        var tokenBeforeWait =
            CookieHelper.GetAccessToken(_httpContextAccessor.HttpContext!.Request);

        await _refreshLock.WaitAsync();
        try
        {
            // Someone else may have already refreshed while we waited for the lock.
            var currentToken =
                CookieHelper.GetAccessToken(_httpContextAccessor.HttpContext!.Request);

            if (!string.IsNullOrWhiteSpace(currentToken) && currentToken != tokenBeforeWait)
                return true; // another request already refreshed it for us

            var refreshToken =
                CookieHelper.GetRefreshToken(_httpContextAccessor.HttpContext!.Request);

            if (string.IsNullOrWhiteSpace(refreshToken))
            {
                Logout();
                return false;
            }

            var request = new RefreshTokenRequestDto { RefreshToken = refreshToken };
            var json = JsonSerializer.Serialize(request);

            var response = await _httpClient.PostAsync(
                "Auth/refresh-token",
                new StringContent(json, Encoding.UTF8, "application/json"));

            if (!response.IsSuccessStatusCode)
            {
                Logout();
                return false;
            }

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<AuthResponseDto>>();

            if (result == null || !result.Success)
            {
                Logout();
                return false;
            }

            CookieHelper.SetAuthenticationCookies(
                _httpContextAccessor.HttpContext!.Response, result.Data);

            return true;
        }
        finally
        {
            _refreshLock.Release();
        }
    }

    private void Logout()
    {
        CookieHelper.ClearAuthenticationCookies(
            _httpContextAccessor.HttpContext!.Response);

        _httpContextAccessor.HttpContext!.Session.Clear();

        _httpContextAccessor.HttpContext.Response.Redirect("/Auth/Login");
    }


    public async Task<T> GetAsync<T>(string url, string overrideToken)
    {
        try
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", overrideToken);

            var response = await _httpClient.GetAsync(url);

            // No refresh-token retry here: an override token is a one-shot value
            // handed in by the caller (e.g. straight from a fresh login response),
            // not something tied to the refresh-cookie flow. If it's unauthorized,
            // that's a real problem, not something a refresh can fix.

            var content = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<T>(content,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
        }
        catch (Exception)
        {
            throw;
        }
    }

    public async Task<T> PostAsync<T>(string url, object body, string overrideToken)
    {
        try
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", overrideToken);

            var response = await _httpClient.PostAsJsonAsync(url, body);

            var content = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<T>(content,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
        }
        catch (Exception)
        {
            throw;
        }
    }


}


