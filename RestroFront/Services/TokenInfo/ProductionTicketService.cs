using RestroFront.Interfaces.Setup;

public class ProductionTicketService : IProductionTicketService
{
    private readonly IMenuService _menu;

    public ProductionTicketService(IMenuService menu)
    {
        _menu = menu;
    }

    public async Task<List<ProductionTicketDto>> BuildProductionTicketsAsync(
        ICollection<OrdersDetailDto> orderDetails)
    {
        if (orderDetails == null || !orderDetails.Any())
            return new List<ProductionTicketDto>();

        // 🔥 GET DISTINCT MENU IDS
        var menuIds = orderDetails
            .Select(x => x.MenuId)
            .Distinct()
            .ToList();

        // 🔥 SINGLE DB CALL
        var menus = await _menu.GetByIdsAsync(menuIds);

        if (menus == null || menus.Count == 0)
            return new List<ProductionTicketDto>();

        // 🔥 FAST LOOKUP
        var menuDict = menus.ToDictionary(x => x.MenuId);

        // 🔥 GROUP BY TOKEN TYPE
        var groupedTickets = orderDetails
            .Where(x => menuDict.ContainsKey(x.MenuId))
            .GroupBy(x => menuDict[x.MenuId].TokenTypeId)
            .Select(group => new ProductionTicketDto
            {
                TokenTypeId = group.Key,

                // optional if you have TokenType table
                TokenTypeName = GetTokenTypeName(group.Key),

                Items = group.Select(item =>
                {
                    var menu = menuDict[item.MenuId];

                    return new ProductionTicketItemDto
                    {
                        MenuId = item.MenuId,
                        MenuName = menu.Name,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice,
                        NetAmount = item.Quantity * item.UnitPrice,
                        IsFree = menu.IsFree
                    };
                }).ToList()
            })
            .ToList();

        return groupedTickets;
    }

    private string GetTokenTypeName(int tokenTypeId)
    {
        return tokenTypeId switch
        {
            1 => "Kitchen",
            2 => "Bar",
            3 => "Coffee",
            _ => "General"
        };
    }
}