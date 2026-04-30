using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace full_stack_Angular___.NET.Services;

public class SupabaseAuthService
{
    private readonly HttpClient _http;
    private readonly string _supabaseUrl;
    private readonly string _supabaseAnonKey;

    public SupabaseAuthService(IConfiguration config, HttpClient http)
    {
        _http = http;
        _supabaseUrl = config["Supabase:Url"] ?? throw new ArgumentNullException("Supabase:Url");
        _supabaseAnonKey = config["Supabase:AnonKey"] ?? throw new ArgumentNullException("Supabase:AnonKey");
        _http.DefaultRequestHeaders.Add("apikey", _supabaseAnonKey);
    }

    public string GetOAuthUrl(string provider, string redirectUrl)
    {
        return $"{_supabaseUrl}/auth/v1/authorize?provider={provider}&redirect_to={Uri.EscapeDataString(redirectUrl)}";
    }

    public async Task<JsonElement?> ExchangeCodeForSession(string code)
    {
        var url = $"{_supabaseUrl}/auth/v1/token?grant_type=pkce";
        var body = new { code };
        var content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");
        var resp = await _http.PostAsync(url, content);
        if (!resp.IsSuccessStatusCode) return null;
        var json = await resp.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<JsonElement>(json);
    }

    public async Task<JsonElement?> GetUser(string accessToken)
    {
        var req = new HttpRequestMessage(HttpMethod.Get, $"{_supabaseUrl}/auth/v1/user");
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        var resp = await _http.SendAsync(req);
        if (!resp.IsSuccessStatusCode) return null;
        var json = await resp.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<JsonElement>(json);
    }
}
