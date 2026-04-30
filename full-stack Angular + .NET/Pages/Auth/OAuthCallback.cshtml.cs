using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using full_stack_Angular___.NET.Data;
using full_stack_Angular___.NET.Models;
using full_stack_Angular___.NET.Services;

namespace full_stack_Angular___.NET.Pages.Auth;

public class OAuthCallbackModel : PageModel
{
    private readonly AppDbContext _db;
    private readonly SupabaseAuthService _supabase;

    public OAuthCallbackModel(AppDbContext db, SupabaseAuthService supabase)
    {
        _db = db;
        _supabase = supabase;
    }

    public string? ErrorMessage { get; set; }

    public async Task<IActionResult> OnGetAsync(string? code, string? access_token)
    {
        JsonElement? userData = null;

        if (!string.IsNullOrEmpty(access_token))
        {
            userData = await _supabase.GetUser(access_token);
        }
        else if (!string.IsNullOrEmpty(code))
        {
            var session = await _supabase.ExchangeCodeForSession(code);
            if (session.HasValue && session.Value.TryGetProperty("access_token", out var token))
            {
                userData = await _supabase.GetUser(token.GetString()!);
            }
        }

        if (!userData.HasValue)
        {
            ErrorMessage = "Could not retrieve user information.";
            return Page();
        }

        var root = userData.Value;
        var email = root.GetProperty("email").GetString() ?? "";
        var provider = "oauth";
        var providerId = root.GetProperty("id").GetString() ?? "";
        var fullName = "";
        var avatar = "";

        if (root.TryGetProperty("user_metadata", out var meta))
        {
            if (meta.TryGetProperty("full_name", out var fn)) fullName = fn.GetString() ?? "";
            if (meta.TryGetProperty("avatar_url", out var av)) avatar = av.GetString() ?? "";
            if (meta.TryGetProperty("iss", out var iss)) provider = iss.GetString() ?? "oauth";
        }

        if (string.IsNullOrEmpty(fullName) && root.TryGetProperty("email", out var em))
            fullName = em.GetString()?.Split('@')[0] ?? "User";

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (user is null)
        {
            user = new User
            {
                Email = email,
                FullName = fullName,
                AuthProvider = provider,
                AuthProviderId = providerId,
                AvatarUrl = avatar,
                EmailVerified = true
            };
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Email, user.Email),
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            new AuthenticationProperties { IsPersistent = true });

        return RedirectToPage("/Blog/Index");
    }
}
