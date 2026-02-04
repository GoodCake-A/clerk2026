using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using System;
using System.Net.Http;
using System.Windows;
using WpfClerk.Services;
using WpfClerk.ViewModels;
using WpfClerk.Views;

namespace WpfClerk
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private static IServiceProvider Services { get; set; } = null!;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            var services = new ServiceCollection();
            ConfigureServices(services, configuration);
            Services = services.BuildServiceProvider();

            var mainWindow = Services.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }

        private static void ConfigureServices(IServiceCollection services, IConfiguration configuration)
        {
            var baseUrl = configuration["Api:BaseUrl"];
            if (string.IsNullOrWhiteSpace(baseUrl))
            {
                baseUrl = "https://petstore.swagger.io/v2/";
            }

            services.AddSingleton(new HttpClient
            {
                BaseAddress = new Uri(baseUrl, UriKind.Absolute)
            });
            services.AddSingleton<IAuthService, AuthenticationService>();
            services.AddSingleton<IRegistrationService, RegistrationService>();
            services.AddSingleton<IDialogService, DialogService>();
            services.AddSingleton<View1ViewModel>();
            services.AddSingleton<View2ViewModel>();
            services.AddSingleton<AuthViewModel>();
            services.AddSingleton<MainViewModel>();
            services.AddTransient<RegistrationViewModel>();
            services.AddTransient<RegistrationWindow>();
            services.AddSingleton<MainWindow>();
        }
    }
}
