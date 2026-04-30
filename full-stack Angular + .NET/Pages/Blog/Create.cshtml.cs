using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using full_stack_Angular___.NET.Data;
using full_stack_Angular___.NET.Models;

namespace full_stack_Angular___.NET.Pages.Blog;

[Authorize]
public class CreateModel : PageModel
{
    private readonly AppDbContext _db;

    public CreateModel(AppDbContext db) => _db = db;

    [BindProperty] public string Title { get; set; } = "";
    [BindProperty] public string? Summary { get; set; }
    [BindProperty] public string Content { get; set; } = "";
    [BindProperty] public string? CoverImageUrl { get; set; }
    [BindProperty] public string? Tags { get; set; }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var post = new BlogPost
        {
            Title = Title,
            Summary = Summary,
            Content = Content,
            CoverImageUrl = CoverImageUrl,
            Tags = Tags,
            AuthorId = userId,
            IsAiGenerated = false
        };

        _db.BlogPosts.Add(post);
        await _db.SaveChangesAsync();

        return RedirectToPage("/Blog/Details", new { id = post.Id });
    }
}
