using MauiApp1.Services;

namespace MauiApp1.Views;

public partial class LanguageSelectionPage : ContentPage
{
    private readonly LocalizationService _localization;

    public LanguageSelectionPage()
    {
        InitializeComponent();
        _localization = LocalizationService.Instance;
        UpdateSelection();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        UpdateSelection();
    }

    private void UpdateSelection()
    {
        var currentLang = _localization.CurrentLanguageCode;

        ArabicCheck.IsVisible = currentLang == "ar";
        FrenchCheck.IsVisible = currentLang == "fr";
        EnglishCheck.IsVisible = currentLang == "en";

        ArabicFrame.BorderColor = currentLang == "ar" ? Color.FromArgb("#6C5CE7") : Colors.Transparent;
        FrenchFrame.BorderColor = currentLang == "fr" ? Color.FromArgb("#6C5CE7") : Colors.Transparent;
        EnglishFrame.BorderColor = currentLang == "en" ? Color.FromArgb("#6C5CE7") : Colors.Transparent;
    }

    private async void OnArabicTapped(object sender, EventArgs e)
    {
        await SelectLanguage("ar");
    }

    private async void OnFrenchTapped(object sender, EventArgs e)
    {
        await SelectLanguage("fr");
    }

    private async void OnEnglishTapped(object sender, EventArgs e)
    {
        await SelectLanguage("en");
    }

    private async Task SelectLanguage(string languageCode)
    {
        _localization.SetLanguage(languageCode);
        UpdateSelection();

        // Show confirmation
        await DisplayAlert(
            _localization["Success"],
            languageCode switch
            {
                "ar" => "تم تغيير اللغة إلى العربية",
                "fr" => "La langue a été changée en français",
                _ => "Language changed to English"
            },
            _localization["OK"]);

        // Navigate back
        await Shell.Current.GoToAsync("..");
    }
}
