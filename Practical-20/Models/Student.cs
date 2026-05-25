using System.ComponentModel.DataAnnotations;

namespace Practical_20.Models;

public class Student : BaseEntity
{
    [Required]
    [MaxLength(100)]
    public required string Name { get; set; }

    [Range(18, 60)]
    public int Age { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; }

    [Required]
    public string Course { get; set; }
}
