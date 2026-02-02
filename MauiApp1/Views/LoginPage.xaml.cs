using Microsoft.Maui.Controls;
using MauiApp1.ViewModels;

namespace MauiApp1.Views
{
    public partial class LoginPage : ContentPage
    {
        public LoginPage(ViewModels.AuthViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}