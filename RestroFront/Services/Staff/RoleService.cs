using Microsoft.AspNetCore.Mvc.Rendering;
using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class RoleService : IRoleService
{
    private readonly IApiClient _apiClient;

    public RoleService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<SelectList> GetRoleDropdownAsync(Guid? selectedId = null, bool includeBlank = false)
    {
        var response = await _apiClient
            .GetAsync<ApiResponse<List<SelectListItem>>>(
                $"Staffs/GetRoles?includeBlank={includeBlank}");

        var list = response.Data ?? new List<SelectListItem>();

        if (selectedId.HasValue)
        {
            foreach (var item in list)
            {
                item.Selected = item.Value == selectedId.ToString();
            }
        }

        return new SelectList(list, "Value", "Text", selectedId?.ToString());
    }

}