using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameDatabaseEditor.Converters
{
    /// <summary>
    /// Converts an item's properties into a display string for list views,
    /// formatted as "Id - Name *" where the asterisk marks treasures.
    /// </summary>
    public class ItemListViewConverter : IMultiValueConverter
    {
        /// <summary>
        /// Converts item values into a formatted display string.
        /// </summary>
        /// <param name="values">An array where [0] is the Id, [1] is the Name, and [2] indicates whether the item is a treasure.</param>
        /// <param name="targetType">The type the binding is targeting.</param>
        /// <param name="parameter">The ignored converter parameter.</param>
        /// <param name="culture">The culture information for the conversion.</param>
        /// <returns>A formatted string like "5 - large diamond *", or an empty string if inputs are invalid.</returns>
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            string output = string.Empty;
            if (values != null && values.Length > 3)
            {
                string isTreasure = (bool)values[2] == true ? "*" : "";
                output = string.Format("{0} - {1} {2}", values[0].ToString(), values[1].ToString(), isTreasure);
            }
            return output;
        }

        /// <summary>
        /// Not supported; this converter is one-way only.
        /// </summary>
        /// <param name="value">The ignored display string.</param>
        /// <param name="targetTypes">The types the binding is targeting.</param>
        /// <param name="parameter">The ignored converter parameter.</param>
        /// <param name="culture">The culture information for the conversion.</param>
        /// <returns>An empty array.</returns>
        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            return Array.Empty<object>();
        }
    }
}
