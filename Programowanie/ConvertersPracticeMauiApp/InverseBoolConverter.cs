using System.Globalization;

namespace ConvertersPracticeMauiApp
{
    // Zadanie 3 – odwraca wartość logiczną (true -> false, false -> true).
    public class InverseBoolConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            => !(value is true);

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => !(value is true);
    }
}
