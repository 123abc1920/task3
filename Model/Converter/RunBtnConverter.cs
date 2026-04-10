using System.Globalization;
using System.Windows.Data;

namespace Cvadro.Model.Converters;

public class RunBtnConverter : IValueConverter
{
    private const string STOP = "Стоп";
    private const string START = "Старт";

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is bool boolValue)
        {
            return boolValue ? STOP : START;
        }

        return STOP;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is string stringValue)
        {
            if (stringValue == STOP)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        return false;
    }
}
