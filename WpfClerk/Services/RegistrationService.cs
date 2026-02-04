using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using WpfClerk.Models;

namespace WpfClerk.Services
{
    public sealed class RegistrationService : IRegistrationService
    {
        private readonly HttpClient httpClient;

        public RegistrationService(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        public async Task<bool> RegisterAsync(UserInfo user, string password)
        {
            var isValid = user != null
                && !string.IsNullOrWhiteSpace(user.Username)
                && !string.IsNullOrWhiteSpace(password);
            if (!isValid)
            {
                return false;
            }

            user.Password = password;

            try
            {
                var response = await httpClient.PostAsJsonAsync("user", user);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }
    }
}
