using MauiApp1.Resources.Strings;
using MauiApp1.Services;

namespace MauiApp1.Helpers
{
    [ContentProperty(nameof(Key))]
    public class TranslateExtension : IMarkupExtension<BindingBase>
    {
        public string? Key { get; set; }

        public BindingBase ProvideValue(IServiceProvider serviceProvider)
        {
            return new Binding
            {
                Mode = BindingMode.OneWay,
                Path = $"[{Key}]",
                Source = LocalizationService.Instance
            };
        }

        object IMarkupExtension.ProvideValue(IServiceProvider serviceProvider)
        {
            return ProvideValue(serviceProvider);
        }
    }

    // Simple static translate helper for code-behind usage
    public static class Translate
    {
        public static string Get(string key)
        {
            return LocalizationService.Instance[key];
        }

        public static string Get(string key, params object[] args)
        {
            var format = LocalizationService.Instance[key];
            return string.Format(format, args);
        }
    }
}
