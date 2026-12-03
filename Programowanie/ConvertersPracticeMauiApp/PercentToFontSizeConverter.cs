using System.Globalization;

namespace ConvertersPracticeMauiApp
{
    // Zadanie 4 – przelicza procent powiększenia (50–200%) na rozmiar czcionki.
    // Przy 100% rozmiar wynosi 20, przy 50% -> 10, przy 200% -> 40.
    public class PercentToFontSizeConverter : IValueConverter
    {
        private const double BaseFontSizeAtHundredPercent = 20;

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            => (value is double percent) ? percent / 100.0 * BaseFontSizeAtHundredPercent : BaseFontSizeAtHundredPercent;

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => (value is double fontSize) ? fontSize / BaseFontSizeAtHundredPercent * 100.0 : 100.0;
    }
}
