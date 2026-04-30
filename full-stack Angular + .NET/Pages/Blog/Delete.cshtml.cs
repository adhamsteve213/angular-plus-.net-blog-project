using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using full_stack_Angular___.NET.Data;
using full_stack_Angular___.NET.Models;

namespace full_stack_Angular___.NET.Pages.Blog;

[Authorize]
public class DeleteModel : PageModel
{
    private readonly AppDbContext _db;

    public DeleteModel(AppDbContext db) => _db = db;

    public BlogPost? Post { get; set; }

    public async Task OnGetAsync(int id)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        Post = await _db.BlogPosts.FirstOrDefaultAsync(p => p.Id == id && p.AuthorId == userId);
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var post = await _db.BlogPosts.FirstOrDefaultAsync(p => p.Id == id && p.AuthorId == userId);

        if (post is not null)
        {
            _db.BlogPosts.Remove(post);
            await _db.SaveChangesAsync();
        }

        return RedirectToPage("/Blog/Index");
    }
}
