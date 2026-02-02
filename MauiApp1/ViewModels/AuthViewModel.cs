using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using MauiApp1.Models;
using MauiApp1.Services;
using MauiApp1.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace MauiApp1.ViewModels
{
    public class AuthViewModel : BaseViewModel
    {
        private readonly SupabaseService _supabaseService;
        private readonly IUserProfileService _profileService;
        
        private string _email = string.Empty;
        private string _password = string.Empty;
        private string _phoneNumber = string.Empty;
        private string _fullName = string.Empty;
        private string _error = string.Empty;

        public string Email 
        { 
            get => _email; 
            set => SetProperty(ref _email, value); 
        }

        public string Password 
        { 
            get => _password; 
            set => SetProperty(ref _password, value); 
        }

        public string PhoneNumber 
        { 
            get => _phoneNumber; 
            set => SetProperty(ref _phoneNumber, value); 
        }

        public string FullName 
        { 
            get => _fullName; 
            set => SetProperty(ref _fullName, value); 
        }

        public string Error 
        { 
            get => _error; 
            set => SetProperty(ref _error, value); 
        }

        public ICommand LoginCommand { get; }
        public ICommand RegisterCommand { get; }
        public ICommand GoToRegisterCommand { get; }
        public ICommand GoToLoginCommand { get; }

        public AuthViewModel(SupabaseService supabase, IUserProfileService profileService)
        {
            _supabaseService = supabase;
            _profileService = profileService;
            
            LoginCommand = new Command(async () => await LoginAsync(), () => !IsBusy);
            RegisterCommand = new Command(async () => await RegisterAsync(), () => !IsBusy);
            
            GoToRegisterCommand = new Command(async () => await GoToRegisterAsync(), () => !IsBusy);
            GoToLoginCommand = new Command(async () => await GoToLoginAsync(), () => !IsBusy);
        }

        private async Task LoginAsync()
        {
            if (IsBusy) return;
            if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password)) 
            { 
                Error = "Email et mot de passe requis."; 
                return; 
            }

            try 
            {
                IsBusy = true;
                Error = string.Empty;
                ((Command)LoginCommand).ChangeCanExecute();

                var (success, error) = await _supabaseService.SignInAsync(Email, Password);
                
                if (success)
                {
                    await MainThread.InvokeOnMainThreadAsync(() =>
                    {
                        var shell = Application.Current!.Handler.MauiContext!.Services.GetRequiredService<AppShell>();
                        Application.Current.MainPage = shell;
                    });
                }
                else 
                { 
                    Error = error; 
                }
            }
            catch (Exception ex) 
            { 
                Error = $"Erreur: {ex.Message}"; 
            }
            finally 
            { 
                IsBusy = false; 
                ((Command)LoginCommand).ChangeCanExecute();
            }
        }

        private async Task RegisterAsync()
        {
            if (IsBusy) return;
            if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password) || 
                string.IsNullOrWhiteSpace(PhoneNumber) || string.IsNullOrWhiteSpace(FullName))
            {
                Error = "Tous les champs sont obligatoires.";
                return;
            }

            if (PhoneNumber.Trim().Length != 8 || !PhoneNumber.Trim().All(char.IsDigit)) 
            { 
                Error = "Le téléphone doit contenir 8 chiffres."; 
                return; 
            }

            try 
            {
                IsBusy = true;
                Error = string.Empty;
                ((Command)RegisterCommand).ChangeCanExecute();

                var (success, error) = await _supabaseService.SignUpAsync(Email, Password, PhoneNumber.Trim());
                
                if (success)
                {
                    // Create User Profile
                    var userIdStr = _supabaseService.UserId;
                    if (!string.IsNullOrEmpty(userIdStr) && Guid.TryParse(userIdStr, out var userId))
                    {
                        var profile = new UserProfile
                        {
                            Id = userId,
                            Email = Email,
                            FullName = FullName,
                            Phone = PhoneNumber,
                            Role = "student",
                            IsActive = true,
                            CreatedAt = DateTime.UtcNow,
                            UpdatedAt = DateTime.UtcNow
                        };
                        
                        var result = await _profileService.CreateProfileAsync(profile);
                        if (!result.Success)
                        {
                            // We don't block here, but we log it
                            Console.WriteLine($"Profile creation failed: {result.Error}");
                        }
                    }

                    await MainThread.InvokeOnMainThreadAsync(async () =>
                    {
                        await Application.Current!.MainPage!.DisplayAlert("Succès", "Compte créé ! Veuillez vous connecter.", "OK");
                        
                        // Safe navigation back to login
                        if (Application.Current.MainPage is NavigationPage nav)
                        {
                            await nav.PopAsync();
                        }
                        else
                        {
                            var loginPage = Application.Current.Handler.MauiContext!.Services.GetRequiredService<Views.LoginPage>();
                            Application.Current.MainPage = new NavigationPage(loginPage);
                        }
                    });
                }
                else 
                { 
                    Error = error; 
                }
            }
            catch (Exception ex) 
            { 
                Error = $"Erreur d'inscription: {ex.Message}"; 
            }
            finally 
            { 
                IsBusy = false; 
                ((Command)RegisterCommand).ChangeCanExecute();
            }
        }

        private async Task GoToRegisterAsync()
        {
            if (IsBusy) return;
            
            try
            {
                if (Application.Current?.MainPage is NavigationPage nav)
                {
                    var registerPage = Application.Current.Handler.MauiContext!.Services.GetRequiredService<Views.RegisterPage>();
                    await nav.PushAsync(registerPage);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Navigation error: {ex.Message}");
            }
        }

        private async Task GoToLoginAsync()
        {
            if (IsBusy) return;

            try
            {
                if (Application.Current?.MainPage is NavigationPage nav)
                {
                    await nav.PopAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Navigation error: {ex.Message}");
            }
        }
    }
}