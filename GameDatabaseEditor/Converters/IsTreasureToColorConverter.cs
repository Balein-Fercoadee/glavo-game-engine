using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameDatabaseEditor.Converters
{
    /// <summary>
    /// Converts a treasure flag into a brush color: green for treasures, default otherwise.
    /// Used to highlight treasure items in list views.
    /// </summary>
    public class IsTreasureToColorConverter : IValueConverter
    {
        /// <summary>
        /// Converts a treasure flag into a brush color.
        /// </summary>
        /// <param name="value">The boolean treasure flag.</param>
        /// <param name="targetType">The type the binding is targeting.</param>
        /// <param name="parameter">The ignored converter parameter.</param>
        /// <param name="culture">The culture information for the conversion.</param>
        /// <returns>A green brush when the item is a treasure; otherwise the default brush.</returns>
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            Brush color = Brush.Default;
            if (value != null)
            {
                color = (bool)value ? Brush.Green : Brush.Default; 
            }
            return color;
        }

        /// <summary>
        /// Not supported; this converter is one-way only.
        /// </summary>
        /// <param name="value">The ignored brush value.</param>
        /// <param name="targetType">The type the binding is targeting.</param>
        /// <param name="parameter">The ignored converter parameter.</param>
        /// <param name="culture">The culture information for the conversion.</param>
        /// <returns>Always null.</returns>
        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return null;
        }
    }
}
