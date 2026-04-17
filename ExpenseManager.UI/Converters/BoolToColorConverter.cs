using System.Globalization;

namespace ExpenseManager.UI.Converters; // <-- Змінено на UI

public class BoolToColorConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool isIncome)
            return isIncome ? Color.FromArgb("#4CAF50") : Color.FromArgb("#F44336");
        return Color.FromArgb("#000000");
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}