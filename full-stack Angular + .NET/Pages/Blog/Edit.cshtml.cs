using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using full_stack_Angular___.NET.Data;

namespace full_stack_Angular___.NET.Pages.Blog;

[Authorize]
public class EditModel : PageModel
{
    private readonly AppDbContext _db;

    public EditModel(AppDbContext db)
    {
        _db = db;
    }

    public int PostId { get; set; }

    [BindProperty] public string Title { get; set; } = "";
    [BindProperty] public string? Summary { get; set; }
    [BindProperty] public string Content { get; set; } = "";
    [BindProperty] public string? CoverImageUrl { get; set; }
    [BindProperty] public string? Tags { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var post = await _db.BlogPosts.FirstOrDefaultAsync(p => p.Id == id && p.AuthorId == userId);
        if (post is null) return RedirectToPage("/Blog/Index");

        PostId = id;
        Title = post.Title;
        Summary = post.Summary;
        Content = post.Content;
        CoverImageUrl = post.CoverImageUrl;
        Tags = post.Tags;

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var post = await _db.BlogPosts.FirstOrDefaultAsync(p => p.Id == id && p.AuthorId == userId);
        if (post is null) return RedirectToPage("/Blog/Index");

        post.Title = Title;
        post.Summary = Summary;
        post.Content = Content;
        post.CoverImageUrl = CoverImageUrl;
        post.Tags = Tags;
        post.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return RedirectToPage("/Blog/Details", new { id });
    }
}
