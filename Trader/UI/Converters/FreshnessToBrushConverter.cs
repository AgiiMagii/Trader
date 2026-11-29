using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using Trader.Business.Products;

namespace Trader.UI.Converters
{
    public class FreshnessToBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (!(value is Freshness freshness))
                return null;

            Color centerColor;
            switch (freshness)
            {
                case Freshness.Fresh:
                    centerColor = Colors.LightGreen;
                    break;
                case Freshness.Normal:
                    centerColor = Colors.Orange;
                    break;
                case Freshness.Expired:
                    centerColor = Colors.Red;
                    break;
                case Freshness.Rotten:
                    centerColor = Colors.Gray;
                    break;
                default:
                    centerColor = Colors.LightGray;
                    break;
            }

            return new RadialGradientBrush
            {
                GradientOrigin = new Point(0.5, 0.5),
                Center = new Point(0.5, 0.5),
                RadiusX = 0.6,
                RadiusY = 0.6,
                GradientStops = new GradientStopCollection
                {
                    new GradientStop(centerColor, 0.0),
                    new GradientStop(Colors.Transparent, 1.0)
                }
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
