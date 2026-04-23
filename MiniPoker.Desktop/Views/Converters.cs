using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace MiniPoker.Desktop.Views;

/// <summary>
/// Converts a card string like "A♠" to a formatted display.
/// </summary>
public class CardColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        string card = value?.ToString() ?? "";
        if (card.Contains("♥") || card.Contains("♦"))
            return new SolidColorBrush(Color.FromRgb(220, 50, 50));
        return new SolidColorBrush(Color.FromRgb(30, 30, 30));
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

public class InverseBoolToVisConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        => value is bool b && !b ? Visibility.Visible : Visibility.Collapsed;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

public class ActiveBorderConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        bool isActive = value is bool b && b;
        return isActive
            ? new SolidColorBrush(Color.FromRgb(240, 192, 64))  // Gold highlight
            : new SolidColorBrush(Colors.Transparent);
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

public class StatusColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        string status = value?.ToString() ?? "";
        return status switch
        {
            "FOLD" => new SolidColorBrush(Color.FromRgb(100, 100, 100)),
            "ALL-IN" => new SolidColorBrush(Color.FromRgb(220, 50, 80)),
            "OUT" => new SolidColorBrush(Color.FromRgb(60, 60, 60)),
            _ => new SolidColorBrush(Color.FromRgb(78, 204, 163))
        };
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
