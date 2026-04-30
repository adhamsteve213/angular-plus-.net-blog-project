using System.ComponentModel.DataAnnotations;

namespace full_stack_Angular___.NET.Models;

public class User
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required, MaxLength(255)]
    public string Email { get; set; } = string.Empty;

    [MaxLength(500)]
    public string PasswordHash { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? AuthProvider { get; set; }

    [MaxLength(500)]
    public string? AuthProviderId { get; set; }

    [MaxLength(500)]
    public string? AvatarUrl { get; set; }

    public bool EmailVerified { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<BlogPost> BlogPosts { get; set; } = new List<BlogPost>();
}
