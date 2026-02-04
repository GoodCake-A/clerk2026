using System.Threading.Tasks;
using WpfClerk.Models;

namespace WpfClerk.Services
{
    public interface IRegistrationService
    {
        Task<bool> RegisterAsync(UserInfo user, string password);
    }
}
