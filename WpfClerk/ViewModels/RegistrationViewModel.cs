using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Threading.Tasks;
using WpfClerk.Models;
using WpfClerk.Services;

namespace WpfClerk.ViewModels
{
    public sealed partial class RegistrationViewModel : ObservableObject
    {
        private readonly IAuthService authService;
        private readonly IRegistrationService registrationService;

        [ObservableProperty]
        private string username = string.Empty;

        [ObservableProperty]
        private string password = string.Empty;

        [ObservableProperty]
        private string firstName = string.Empty;

        [ObservableProperty]
        private string lastName = string.Empty;

        [ObservableProperty]
        private string email = string.Empty;

        [ObservableProperty]
        private string phone = string.Empty;

        public event EventHandler<DialogCloseRequestedEventArgs>? RequestClose;

        public RegistrationViewModel(IAuthService authService, IRegistrationService registrationService)
        {
            this.authService = authService;
            this.registrationService = registrationService;
        }

        private bool CanRegister()
        {
            return !string.IsNullOrWhiteSpace(Username)
                && !string.IsNullOrWhiteSpace(Password)
                && !string.IsNullOrWhiteSpace(FirstName)
                && !string.IsNullOrWhiteSpace(LastName)
                && !string.IsNullOrWhiteSpace(Phone);
        }

        [RelayCommand(CanExecute = nameof(CanRegister))]
        private async Task RegisterAsync()
        {
            var user = new UserInfo
            {
                Username = Username,
                FirstName = FirstName,
                LastName = LastName,
                Email = Email,
                Phone = Phone
            };

            var success = await registrationService.RegisterAsync(user, Password);
            if (success)
            {
                var authResult = await authService.AuthorizeAsync(Username, Password);
                if (authResult == AuthResult.Success)
                {
                    RequestClose?.Invoke(this, new DialogCloseRequestedEventArgs(true));
                }
            }
        }

        [RelayCommand]
        private void Cancel()
        {
            RequestClose?.Invoke(this, new DialogCloseRequestedEventArgs(false));
        }

        partial void OnUsernameChanged(string value) => RegisterCommand.NotifyCanExecuteChanged();
        partial void OnPasswordChanged(string value) => RegisterCommand.NotifyCanExecuteChanged();
        partial void OnFirstNameChanged(string value) => RegisterCommand.NotifyCanExecuteChanged();
        partial void OnLastNameChanged(string value) => RegisterCommand.NotifyCanExecuteChanged();
        partial void OnEmailChanged(string value) => RegisterCommand.NotifyCanExecuteChanged();
        partial void OnPhoneChanged(string value) => RegisterCommand.NotifyCanExecuteChanged();
    }
}
