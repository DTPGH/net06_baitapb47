using System.ComponentModel.DataAnnotations;

public class CategoryCreateDTO
{
    [Required]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters.")]
    public string Name { get; set; } = string.Empty;

    [Required]
    public int ShopId { get; set; }

}