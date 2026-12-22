using System.Globalization;
using GameEngine.GameData;

namespace GameDatabaseEditor
{
    /// <summary>
    /// Converts an object's existence into a boolean, used to enable or disable
    /// buttons based on whether a list item is selected.
    /// </summary>
    public class ObjectExistanceToBoolConverter : IValueConverter
    {
        /// <summary>
        /// Converts an object into a boolean indicating whether it exists and is selectable.
        /// </summary>
        /// <param name="value">The selected object, typically from a CollectionView.</param>
        /// <param name="targetType">The type the binding is targeting.</param>
        /// <param name="parameter">When set to 'word', only objects with an Id greater than 15 (non-sacred words) are considered visible.</param>
        /// <param name="culture">The culture information for the conversion.</param>
        /// <returns>True if the object exists and meets the visibility criteria; otherwise false.</returns>
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            bool isVisible;
            if (value == null)
            {
                isVisible = false;
            }
            else
            {
                if (parameter == null)
                {
                    isVisible = true;
                }
                else
                {
                    var selectedWord = (IIdentifiable)value;
                    isVisible = selectedWord.Id > 15;
                }
            }
            return isVisible;
        }

        /// <summary>
        /// Converts a boolean back into a new Room object when true.
        /// </summary>
        /// <param name="value">The boolean value to convert.</param>
        /// <param name="targetType">The type the binding is targeting.</param>
        /// <param name="parameter">The ignored converter parameter.</param>
        /// <param name="culture">The culture information for the conversion.</param>
        /// <returns>A new Room when the value is true; otherwise null.</returns>
        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return value is true ? new Room() : null;
        }
    }
}
