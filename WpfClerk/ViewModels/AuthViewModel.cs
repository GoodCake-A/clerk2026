using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Threading;
using WpfClerk.Models;
using WpfClerk.Services;

namespace WpfClerk.ViewModels
{
    public sealed partial class AuthViewModel : ObservableObject, IDisposable
    {
        private readonly IAuthService authService;
        private readonly IDialogService dialogService;

        [ObservableProperty] private string username = string.Empty;
        [ObservableProperty] private string password = string.Empty;
        [ObservableProperty] private bool isInProgress;
        [ObservableProperty] private string statusMessage = string.Empty;

        public AuthViewModel(IAuthService authService, IDialogService dialogService)
        {
            this.authService = authService;
            this.dialogService = dialogService;
            authService.CurrentUserChanged += OnCurrentUserChanged;
        }

        public bool IsAuthenticated => authService.CurrentUser is not null;
        public string CurrentUsername => authService.CurrentUser?.Username ?? string.Empty;

        public void Dispose()
            => authService.CurrentUserChanged -= OnCurrentUserChanged;

        private void OnCurrentUserChanged(UserInfo? user)
        {
            OnPropertyChanged(nameof(IsAuthenticated));
            OnPropertyChanged(nameof(CurrentUsername));
            if (IsAuthenticated)
            {
                StatusMessage = string.Empty;
            }
            LoginCommand.NotifyCanExecuteChanged();
        }

        private bool CanLogin() =>
            !IsInProgress
            && !IsAuthenticated
            && !string.IsNullOrWhiteSpace(Username)
            && !string.IsNullOrWhiteSpace(Password);

        [RelayCommand(CanExecute = nameof(CanLogin))]
        private async Task LoginAsync()
        {
            IsInProgress = true;
            StatusMessage = string.Empty;
            try
            {
                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));
                var result = await authService.AuthorizeAsync(Username, Password, cts.Token);
                if (result == AuthResult.Success)
                {
                    Password = string.Empty; // auth state will come from service
                    StatusMessage = string.Empty;
                    return;
                }

                StatusMessage = result == AuthResult.Timeout
                    ? "Превышено время ожидания"
                    : "Неверный логин или пароль";
            }
            finally
            {
                IsInProgress = false;
            }
        }

        [RelayCommand]
        private async Task RegisterAsync()
        {
            await dialogService.ShowRegistrationDialogAsync();
        }

        [RelayCommand]
        private async Task SignOutAsync()
        {
            IsInProgress = true;
            try
            {
                await authService.SignOutAsync();
                // auth state will come from service
            }
            finally
            {
                IsInProgress = false;
            }
        }

        partial void OnUsernameChanged(string value)
        {
            StatusMessage = string.Empty;
            LoginCommand.NotifyCanExecuteChanged();
        }

        partial void OnPasswordChanged(string value)
        {
            StatusMessage = string.Empty;
            LoginCommand.NotifyCanExecuteChanged();
        }
        partial void OnIsInProgressChanged(bool value) => LoginCommand.NotifyCanExecuteChanged();
        partial void OnStatusMessageChanged(string value) => OnPropertyChanged(nameof(HasStatusMessage));

        public bool HasStatusMessage => !string.IsNullOrWhiteSpace(StatusMessage);
    }
}
