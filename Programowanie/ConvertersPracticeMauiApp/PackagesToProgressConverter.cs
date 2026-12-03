using System.Globalization;

namespace ConvertersPracticeMauiApp
{
    // Zadanie 1 – przelicza liczbę przygotowanych przesyłek (0–20) na postęp paska (0–1).
    public class PackagesToProgressConverter : IValueConverter
    {
        private const int PlannedPackages = 20;

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is int packagesCount)
                return Math.Clamp(packagesCount / (double)PlannedPackages, 0.0, 1.0);

            return 0.0;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is double progress)
                return Math.Clamp((int)Math.Round(progress * PlannedPackages), 0, PlannedPackages);

            return 0;
        }
    }
}
