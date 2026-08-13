using System.ComponentModel.DataAnnotations;


public class TokenTypeViewModel
{
    public int TokenTypeId { get; set; }
    public string Name { get; set; }
    public string Alias { get; set; }
    public string? Description { get; set; }
}
