using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;
using System.Windows;
using WpfClerk.ViewModels;
using WpfClerk.Views;

namespace WpfClerk.Services
{
    public sealed class DialogService : IDialogService
    {
        private readonly IServiceProvider serviceProvider;

        public DialogService(IServiceProvider serviceProvider)
        {
            this.serviceProvider = serviceProvider;
        }

        public Task<bool> ShowRegistrationDialogAsync()
        {
            var window = serviceProvider.GetRequiredService<RegistrationWindow>();
            var viewModel = serviceProvider.GetRequiredService<RegistrationViewModel>();

            window.DataContext = viewModel;
            if (Application.Current?.MainWindow != null)
            {
                window.Owner = Application.Current.MainWindow;
            }

            viewModel.RequestClose += (_, args) =>
            {
                window.DialogResult = args.DialogResult;
                window.Close();
            };

            var result = window.ShowDialog();
            return Task.FromResult(result == true);
        }
    }
}
