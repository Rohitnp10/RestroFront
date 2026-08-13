public class MenuPdfDto
{

    public List<MenuHeaderPdfDto> Headers { get; set; }

}



public class MenuHeaderPdfDto
{

    public string Title { get; set; }


    public List<MenuPdfItemDto> Items { get; set; }

}



public class MenuPdfItemDto
{

    public int MenuId { get; set; }


    public string MenuName { get; set; }


    public decimal Price { get; set; }


    public List<MenuVariationPdfDto> Variations { get; set; }
        = new();


    public List<MenuAddonPdfDto> Addons { get; set; }
        = new();


    public List<MenuToppingPdfDto> Toppings { get; set; }
        = new();

}



public class MenuVariationPdfDto
{

    public string Name { get; set; }

    public decimal Price { get; set; }

}



public class MenuAddonPdfDto
{

    public string Name { get; set; }

    public decimal Price { get; set; }

}



public class MenuToppingPdfDto
{

    public string Name { get; set; }

    public decimal Price { get; set; }

}