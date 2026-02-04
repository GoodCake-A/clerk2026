using CommunityToolkit.Mvvm.ComponentModel;
using WpfClerk.Models;
using WpfClerk.Services;

namespace WpfClerk.ViewModels
{
    public sealed partial class View1ViewModel : TabViewModel
    {
        private readonly IAuthService authService;

        [ObservableProperty] private bool isAuthenticated;
        [ObservableProperty] private long userId;
        [ObservableProperty] private string firstName = string.Empty;
        [ObservableProperty] private string lastName = string.Empty;
        [ObservableProperty] private string email = string.Empty;
        [ObservableProperty] private string phone = string.Empty;

        public override string Title => "View 1";

        public View1ViewModel(IAuthService authService)
        {
            this.authService = authService;
            UpdateFromUser(authService.CurrentUser);
            authService.CurrentUserChanged += OnCurrentUserChanged;
        }

        private void OnCurrentUserChanged(UserInfo? user)
        {
            UpdateFromUser(user);
        }

        private void UpdateFromUser(UserInfo? user)
        {
            IsAuthenticated = user is not null;
            UserId = user?.Id ?? 0;
            FirstName = user?.FirstName ?? string.Empty;
            LastName = user?.LastName ?? string.Empty;
            Email = user?.Email ?? string.Empty;
            Phone = user?.Phone ?? string.Empty;
        }
    }
}
