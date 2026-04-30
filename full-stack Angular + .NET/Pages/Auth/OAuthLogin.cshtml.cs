using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using full_stack_Angular___.NET.Services;

namespace full_stack_Angular___.NET.Pages.Auth;

public class OAuthLoginModel : PageModel
{
    private readonly SupabaseAuthService _supabase;

    public OAuthLoginModel(SupabaseAuthService supabase)
    {
        _supabase = supabase;
    }

    public IActionResult OnGet(string provider)
    {
        if (string.IsNullOrEmpty(provider))
            return RedirectToPage("/Auth/Login");

        var redirectUrl = $"{Request.Scheme}://{Request.Host}/Auth/OAuthCallback";
        var oauthUrl = _supabase.GetOAuthUrl(provider, redirectUrl);
        return Redirect(oauthUrl);
    }
}
