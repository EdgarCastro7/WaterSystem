using System.Net.Http.Json;
using System.Text.Json;

namespace WaterSystem.Mobile.Services;

public class AuthService
{
    private readonly HttpClient _httpClient;

    private const string ApiUrl = "https://watersystem1.runasp.net/";

    public AuthService()
    {
#if DEBUG
        var handler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback =
                (message, certificate, chain, errors) => true
        };

        _httpClient = new HttpClient(handler);
#else
        _httpClient = new HttpClient();
#endif

        _httpClient.BaseAddress = new Uri(ApiUrl);
    }

    public async Task<LoginResponse?> LoginAsync(string email, string password)
    {
        try
        {
            var loginData = new
            {
                email,
                password
            };

            var response = await _httpClient.PostAsJsonAsync(
                "api/AuthApi/login",
                loginData);

            var responseContent = await response.Content.ReadAsStringAsync();

            System.Diagnostics.Debug.WriteLine(
                $"LOGIN STATUS: {(int)response.StatusCode}");

            System.Diagnostics.Debug.WriteLine(
                $"LOGIN RESPONSE: {responseContent}");

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            var result = System.Text.Json.JsonSerializer
                .Deserialize<LoginResponse>(
                    responseContent,
                    new System.Text.Json.JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

            if (result?.Token != null)
            {
                await SecureStorage.Default.SetAsync(
                    "auth_token",
                    result.Token);
            }

            return result;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                $"LOGIN ERROR: {ex}");

            return null;
        }
    }
}

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;

    public DateTime Expiration { get; set; }

    public UserInfo User { get; set; } = new();
}

public class UserInfo
{
    public string Id { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public string? PhoneNumber { get; set; }

    public string? ImageUrl { get; set; }
}
