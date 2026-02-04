using System.Threading.Tasks;

namespace WpfClerk.Services
{
    public interface IDialogService
    {
        Task<bool> ShowRegistrationDialogAsync();
    }
}
