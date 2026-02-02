using MauiApp1.Services;
using Microsoft.Extensions.DependencyInjection;

namespace MauiApp1.Views
{
    public partial class LoadingPage : ContentPage
    {
        private readonly IServiceProvider _services;
        private bool _isInitializing = false;

        public LoadingPage(IServiceProvider services)
        {
            InitializeComponent();
            _services = services;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            
            // Prevent multiple initialization calls if OnAppearing triggers twice
            if (_isInitializing) return;
            _isInitializing = true;

            await InitializeAppAsync();
        }

        private async Task InitializeAppAsync()
        {
            try
            {
                var supabaseService = _services.GetRequiredService<SupabaseService>();
                
                // 1. Start initialization with a hard timeout of 8 seconds
                // We don't await it directly to allow for a combined timeout logic
                var initTask = supabaseService.InitializeAsync(7000);
                var delayTask = Task.Delay(8000);

                // Wait for either initialization to finish or the global timeout
                var completedTask = await Task.WhenAny(initTask, delayTask);

                if (completedTask == delayTask)
                {
                    Console.WriteLine("Global startup timeout reached.");
                }

                // 2. Determine destination safely on UI thread
                await MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    try
                    {
                        // Even if init failed/timed out, we check session. 
                        // If it's cached locally, we might still be able to enter.
                        bool hasSession = false;
                        try 
                        {
                            hasSession = supabaseService.Client.Auth.CurrentSession != null;
                        }
                        catch { /* Ignore errors here */ }

                        if (hasSession)
                        {
                            var shell = _services.GetRequiredService<AppShell>();
                            Application.Current!.MainPage = shell;
                        }
                        else
                        {
                            var loginPage = _services.GetRequiredService<LoginPage>();
                            Application.Current!.MainPage = new NavigationPage(loginPage);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Navigation error in LoadingPage: {ex.Message}");
                        // Absolute fallback to a new LoginPage instance
                        var loginPage = _services.GetRequiredService<LoginPage>();
                        Application.Current!.MainPage = new NavigationPage(loginPage);
                    }
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Critical init error: {ex.Message}");
                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    var loginPage = _services.GetRequiredService<LoginPage>();
                    Application.Current!.MainPage = new NavigationPage(loginPage);
                });
            }
            finally
            {
                _isInitializing = false;
            }
        }
    }
}
