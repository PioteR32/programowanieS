using System.Globalization;

namespace ConvertersPracticeMauiApp
{
    // Zadanie 2 – zwraca true tylko wtedy, gdy tekst zawiera co najmniej jeden znak inny niż biały.
    public class TextHasContentConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            => value is string text && !string.IsNullOrWhiteSpace(text);

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }
}
