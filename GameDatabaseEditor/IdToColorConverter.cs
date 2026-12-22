using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameDatabaseEditor
{
    /// <summary>
    /// Converts a numeric value into a border brush: red when the value is invalid
    /// (unset or empty), transparent when it is valid. Used to highlight required
    /// fields that still need input.
    /// </summary>
    public class IdToColorConverter : IValueConverter
    {
        /// <summary>
        /// Converts a numeric value into a validation brush.
        /// </summary>
        /// <param name="value">The numeric value to validate, such as a text length or a picker's selected index.</param>
        /// <param name="targetType">The type the binding is targeting.</param>
        /// <param name="parameter">When provided, a value of 0 is considered valid; otherwise only values greater than -1 are valid.</param>
        /// <param name="culture">The culture information for the conversion.</param>
        /// <returns>A red brush when the value is invalid, otherwise a transparent brush.</returns>
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            Brush brushColor = Brush.Red;
            if (value != null)
            {
                int numberToCompare;
                if(parameter == null)
                {
                    numberToCompare = -1;
                }
                else
                {
                    numberToCompare = 0;
                }

                brushColor = (int)value > numberToCompare ? Brush.Transparent : Brush.Red;
            }
            return brushColor;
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
