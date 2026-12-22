using System.Globalization;

namespace GameDatabaseEditor
{
    /// <summary>
    /// Converts a parameter into a list of enum values for use in Picker ItemsSource bindings.
    /// </summary>
    public class EnumTypeToValuesConverter : IValueConverter
    {
        /// <summary>
        /// Converts the parameter (enum type name) into a list of its values.
        /// </summary>
        /// <param name="value">The bound value (ignored).</param>
        /// <param name="targetType">The type the binding is targeting.</param>
        /// <param name="parameter">The enum type name (e.g., "ActionConditions" or "ActionCommands").</param>
        /// <param name="culture">The culture information for the conversion.</param>
        /// <returns>A list of enum values, or null if the type cannot be found.</returns>
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (parameter is not string typeName)
            {
                return null;
            }

            var enumType = System.Type.GetType($"GameEngine.GameData.{typeName}, GameEngine");
            if (enumType == null || !enumType.IsEnum)
            {
                return null;
            }

            return System.Enum.GetValues(enumType);
        }

        /// <summary>
        /// Not supported; this converter is one-way only.
        /// </summary>
        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return null;
        }
    }
}