//IValueConverter osztály =>
//"Nyugalomban" állapotnál zöld,
//"Enyhe mozgás" állapotnál narancssárga,
// "Erős mozgás" állapotnál pedig piros színt ad vissza

using System.Globalization;

namespace MobileMotionTracker.Converters
{
    public class MotionStateColorConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            string? state = value?.ToString();

            return state switch
            {
                "Nyugalomban" => Colors.Green,
                "Enyhe mozgás" => Colors.Orange,
                "Erős mozgás" => Colors.Red,
                _ => Colors.Gray
            };
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotSupportedException("MotionStateColorConverter is one-way only.");
        }
    }
}