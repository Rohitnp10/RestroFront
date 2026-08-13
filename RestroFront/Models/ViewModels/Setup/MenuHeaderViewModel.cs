using System.ComponentModel.DataAnnotations;


public class MenuHeaderViewModel
{
    public int MenuHeaderId { get; set; }

    [Required]
    [StringLength(100)]
    public string Title { get; set; } = null!;

    [StringLength(500)]
    public string? Description { get; set; }
}
