using Microsoft.Maui.Controls;

namespace MauiApp1.Views
{
    public class SafetyPage : ContentPage
    {
        public SafetyPage(string message = "Rendering Engine Working!")
        {
            BackgroundColor = Colors.White;
            Content = new VerticalStackLayout
            {
                VerticalOptions = LayoutOptions.Center,
                HorizontalOptions = LayoutOptions.Center,
                Children = {
                    new Label { 
                        Text = "DEWIN Diagnostic Page", 
                        FontSize = 24, 
                        TextColor = Colors.Black,
                        HorizontalOptions = LayoutOptions.Center 
                    },
                    new Label { 
                        Text = message, 
                        FontSize = 16, 
                        TextColor = Colors.DarkGreen,
                        HorizontalOptions = LayoutOptions.Center,
                        Margin = new Thickness(0, 20)
                    }
                }
            };
        }
    }
}
