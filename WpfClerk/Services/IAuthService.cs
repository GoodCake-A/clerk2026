using System;
using System.Threading.Tasks;
using WpfClerk.Models;

namespace WpfClerk.Services
{
    public interface IAuthService
    {
        Task<AuthResult> AuthorizeAsync(string username, string password, CancellationToken ct = default);
        Task SignOutAsync(CancellationToken ct = default);
        UserInfo? CurrentUser { get; }
        event Action<UserInfo?>? CurrentUserChanged;
    }
}
