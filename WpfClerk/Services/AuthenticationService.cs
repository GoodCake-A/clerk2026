using System;
using System.Net.Http;
using System.Net.Http.Json;
using WpfClerk.Models;

namespace WpfClerk.Services
{
    public sealed class AuthenticationService : IAuthService
    {
        private readonly HttpClient httpClient;
        private UserInfo? currentUser;

        public AuthenticationService(HttpClient httpClient) => this.httpClient = httpClient;

        public event Action<UserInfo?>? CurrentUserChanged;

        public UserInfo? CurrentUser
        {
            get => currentUser;
            private set
            {
                if (ReferenceEquals(currentUser, value)) return;
                currentUser = value;
                CurrentUserChanged?.Invoke(currentUser);
            }
        }

        public async Task<AuthResult> AuthorizeAsync(string username, string password, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                CurrentUser = null;
                return AuthResult.InvalidLogin;
            }

            try
            {
                var existingUser = await FetchUserAsync(username, ct);
                if (existingUser is null)
                {
                    CurrentUser = null;
                    return AuthResult.InvalidLogin;
                }

                // Prefer POST with body in real apps:
                var uri = $"user/login?username={Uri.EscapeDataString(username)}&password={Uri.EscapeDataString(password)}";
                var response = await httpClient.GetAsync(uri, ct);

                if (!response.IsSuccessStatusCode)
                {
                    CurrentUser = null;
                    return AuthResult.InvalidLogin;
                }

                CurrentUser = existingUser;
                return AuthResult.Success;
            }
            catch (OperationCanceledException)
            {
                CurrentUser = null;
                return AuthResult.Timeout;
            }
            catch
            {
                CurrentUser = null;
                return AuthResult.InvalidLogin;
            }
        }

        public async Task SignOutAsync(CancellationToken ct = default)
        {
            try { await httpClient.GetAsync("user/logout", ct); }
            catch (OperationCanceledException) { throw; }
            catch { /* ignore */ }

            CurrentUser = null;
        }

        private async Task<UserInfo?> FetchUserAsync(string username, CancellationToken ct)
        {
            var response = await httpClient.GetAsync($"user/{Uri.EscapeDataString(username)}", ct);
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<UserInfo>(cancellationToken: ct);
        }

    }
}
