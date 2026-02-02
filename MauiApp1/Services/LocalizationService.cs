using System.ComponentModel;
using System.Globalization;
using MauiApp1.Resources.Strings;

namespace MauiApp1.Services
{
    public class LocalizationService : INotifyPropertyChanged
    {
        private static LocalizationService? _instance;
        public static LocalizationService Instance => _instance ??= new LocalizationService();

        public event PropertyChangedEventHandler? PropertyChanged;

        private CultureInfo _currentCulture;

        public LocalizationService()
        {
            // Load saved language or default to Arabic
            var savedLanguage = Preferences.Get("AppLanguage", "ar");
            _currentCulture = new CultureInfo(savedLanguage);
            SetCulture(_currentCulture);
        }

        public CultureInfo CurrentCulture
        {
            get => _currentCulture;
            private set
            {
                if (_currentCulture != value)
                {
                    _currentCulture = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CurrentCulture)));
                }
            }
        }

        public string CurrentLanguageCode => _currentCulture.TwoLetterISOLanguageName;

        public bool IsRightToLeft => CurrentLanguageCode == "ar";

        public FlowDirection FlowDirection => IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;

        public string this[string key]
        {
            get
            {
                var value = AppResources.ResourceManager.GetString(key, _currentCulture);
                return value ?? key;
            }
        }

        public void SetLanguage(string languageCode)
        {
            var culture = new CultureInfo(languageCode);
            SetCulture(culture);
            Preferences.Set("AppLanguage", languageCode);
        }

        private void SetCulture(CultureInfo culture)
        {
            CurrentCulture = culture;
            CultureInfo.CurrentCulture = culture;
            CultureInfo.CurrentUICulture = culture;
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;

            // Clear the ResourceManager cache to force reloading strings
            AppResources.ResourceManager.ReleaseAllResources();

            // Notify all subscribers that language changed - use Item[] for indexer bindings
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Item[]"));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsRightToLeft)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(FlowDirection)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CurrentLanguageCode)));

            // Also notify with null to refresh all bindings
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
        }

        public string GetString(string key)
        {
            return this[key];
        }

        public static List<LanguageOption> AvailableLanguages => new()
        {
            new LanguageOption { Code = "ar", Name = "العربية", NativeName = "العربية", IsRtl = true },
            new LanguageOption { Code = "fr", Name = "Français", NativeName = "Français", IsRtl = false },
            new LanguageOption { Code = "en", Name = "English", NativeName = "English", IsRtl = false }
        };

        public LanguageOption GetCurrentLanguageOption()
        {
            return AvailableLanguages.FirstOrDefault(l => l.Code == CurrentLanguageCode)
                   ?? AvailableLanguages[0];
        }
    }

    public class LanguageOption
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string NativeName { get; set; } = string.Empty;
        public bool IsRtl { get; set; }
    }
}
