using Microsoft.AspNetCore.Mvc.Rendering;

namespace RestroFront.Interfaces.Setup;

public interface IRoleService
{
    Task<SelectList> GetRoleDropdownAsync(Guid? selectedId = null, bool includeBlank = true);
}