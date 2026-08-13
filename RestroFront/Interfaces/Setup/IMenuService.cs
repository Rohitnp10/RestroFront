using RestaurantManagementSystem.Application.Dtos.MenuFilter;
using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Models.DTOs.Orders;
using RestroFront.Models.DTOs.Setup.MenuCardDtos;


public interface IMenuService
{
    Task<PagedResult<MenuDto>> GetAllAsync(
       int page = 1,
       int pageSize = 10,
       string? search = null);

    Task<MenuHierarchyResponseDto> GetAllMenuHierarchyAsync(
   int page = 1,
   int pageSize = 10,
   string? search = null);

    Task<List<MenuDto>?> GetByIdsAsync(List<int> ids);
    Task<MenuDto?> GetByIdAsync(int id);

    Task<int> CreateAsync(MenuDto model);

    Task<bool> UpdateAsync(MenuDto model);

    Task<bool> DeleteAsync(int id);
    MenuOrderUiDto BuildMenuTree(MenuHierarchyResponseDto data);


    //Checks

    Task<bool> CheckMenuHeaderExistsByMenuHeaderId(int MenuHeaderId, int BranchId);
    Task<bool> CheckMenuExistsByMenuId(int MenuId, int BranchId);
    Task<bool> CheckMenuVariationExistsByMenuVariationId(int MenuVariationId, int BranchId);
    Task<bool> CheckMenuAddonExistsByMenuAddonId(int MenuAddonId, int BranchId);
    Task<bool> CheckMenuToppingExistsByMenuToppingId(int MenuToppingId, int BranchId);

    //MenuCard
    Task<MenuCardResponseDto> GetMenuCardAsync(int branchId);
    Task<MenuFilterResultDto> SearchMenusAsync(
      string? searchText,
      int branchId,
      int? menuHeaderId = null,
      int pageNumber = 1,
      int pageSize = 30);



}
