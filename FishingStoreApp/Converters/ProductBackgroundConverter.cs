using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using FishingStoreApp.Models;

namespace FishingStoreApp.Converters
{
    public class ProductBackgroundConverter : IValueConverter
    {
        private static readonly Brush NormalBrush =
            Brushes.White;

        private static readonly Brush DiscountBrush =
            (Brush)new BrushConverter().ConvertFrom("#73f6ff")!;

        private static readonly Brush OutOfStockBrush =
            (Brush)new BrushConverter().ConvertFrom("#fc7c84")!;

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Product p)
            {
                if (p.QuantityInStock <= 0)
                    return OutOfStockBrush;

                if (p.DiscountPercent > 0)
                    return DiscountBrush;
            }

            return NormalBrush;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => Binding.DoNothing;
    }
}
