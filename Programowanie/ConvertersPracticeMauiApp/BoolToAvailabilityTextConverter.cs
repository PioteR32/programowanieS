using System.Globalization;

namespace ConvertersPracticeMauiApp
{
    // Zadanie 9 – zamienia dostępność książki na komunikat tekstowy.
    public class BoolToAvailabilityTextConverter : IValueConverter
    {
        public const string Available = "Dostępna";
        public const string Borrowed = "Wypożyczona";

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            => (value is true) ? Available : Borrowed;

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => value switch
        {
            string text when string.Equals(text, Available, StringComparison.Ordinal) => true,
            string text when string.Equals(text, Borrowed, StringComparison.Ordinal) => false,
            _ => throw new NotSupportedException()
        };
    }
}
