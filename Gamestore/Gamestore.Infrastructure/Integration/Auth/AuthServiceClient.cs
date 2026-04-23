using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Gamestore.Application.Abstractions.Integration;

namespace Gamestore.Infrastructure.Integration.Auth;

public sealed class AuthServiceClient(HttpClient http) : IAuthServiceClient
{
    private readonly HttpClient _http = http;

    public async Task<AuthUserInfo> AuthenticateAsync(string email, string password, CancellationToken ct = default)
    {
        var request = new AuthRequest
        {
            Email = email,
            Password = password,
        };

        using var response = await _http.PostAsJsonAsync("api/auth", request, ct);

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException("Invalid credentials.");
        }

        var dto = await response.Content.ReadFromJsonAsync<AuthResponse>(cancellationToken: ct)
                  ?? throw new InvalidOperationException("Auth service returned empty response.");

        return new AuthUserInfo
        {
            Email = dto.Email,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
        };
    }

    public async Task CreateUserAsync(
        string email,
        string firstName,
        string lastName,
        string password,
        CancellationToken ct = default)
    {
        var request = new AuthCreateUserRequest
        {
            Email = email,
            FirstName = firstName,
            LastName = lastName,
            Password = password,
            ConfirmPassword = password,
        };

        using var response = await _http.PostAsJsonAsync("api/users", request, ct);
        await EnsureSuccessOrThrowAsync(response, ct);
    }

    public async Task UpdateUserAsync(
        string originalEmail,
        string email,
        string firstName,
        string lastName,
        string password,
        CancellationToken ct = default)
    {
        var request = new AuthUpdateUserRequest
        {
            Email = email,
            FirstName = firstName,
            LastName = lastName,
            Password = password,
            ConfirmPassword = password,
        };

        var url = $"api/users?originalEmail={Uri.EscapeDataString(originalEmail)}";
        using var response = await _http.PutAsJsonAsync(url, request, ct);
        await EnsureSuccessOrThrowAsync(response, ct);
    }

    public async Task DeleteUserAsync(string email, CancellationToken ct = default)
    {
        var json = JsonSerializer.Serialize(email);

        using var msg = new HttpRequestMessage(HttpMethod.Delete, "api/users")
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json"),
        };

        using var response = await _http.SendAsync(msg, ct);
        await EnsureSuccessOrThrowAsync(response, ct);
    }

    private static void EnsureSuccessOrThrow(HttpResponseMessage response)
    {
        ArgumentNullException.ThrowIfNull(response);

        if (response.IsSuccessStatusCode)
        {
            return;
        }

        if (response.StatusCode == HttpStatusCode.BadRequest)
        {
            throw new ArgumentException("AuthService: bad request.");
        }

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            throw new KeyNotFoundException("AuthService: not found.");
        }

        if (response.StatusCode == HttpStatusCode.Conflict)
        {
            throw new InvalidOperationException("AuthService: conflict.");
        }
    }

    private static async Task EnsureSuccessOrThrowAsync(HttpResponseMessage response, CancellationToken ct)
    {
        EnsureSuccessOrThrow(response);

        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var raw = await response.Content.ReadAsStringAsync(ct);
        throw new InvalidOperationException($"AuthService: unexpected error ({(int)response.StatusCode}). {raw}");
    }
}