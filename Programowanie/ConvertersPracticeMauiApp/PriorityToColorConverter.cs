using System.Globalization;

namespace ConvertersPracticeMauiApp
{
    // Zadanie 7 – zamienia nazwę priorytetu zgłoszenia na kolor oznaczenia.
    public class PriorityToColorConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) => value switch
        {
            "Ważny" => Colors.Orange,
            "Pilny" => Colors.Red,
            _ => Colors.Gray
        };

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }
}
