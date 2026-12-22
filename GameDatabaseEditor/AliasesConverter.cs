using System.Globalization;

namespace GameDatabaseEditor
{
    /// <summary>
    /// Converts a word's alias list to and from a comma-separated string so it can be
    /// edited in a single text field. Used by the Word editor's Aliases entry.
    /// </summary>
    public class AliasesConverter : IValueConverter
    {
        /// <summary>
        /// Joins an alias list into a comma-separated string for display.
        /// </summary>
        /// <param name="value">The alias list (<see cref="List{T}"/> of string) to display.</param>
        /// <param name="targetType">The type the binding is targeting.</param>
        /// <param name="parameter">Not used.</param>
        /// <param name="culture">The culture information for the conversion.</param>
        /// <returns>A comma-separated string of the aliases, or an empty string when null.</returns>
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is IEnumerable<string> aliases)
            {
                return string.Join(", ", aliases);
            }
            return string.Empty;
        }

        /// <summary>
        /// Splits a comma-separated string back into an alias list.
        /// </summary>
        /// <param name="value">The comma-separated text entered by the user.</param>
        /// <param name="targetType">The type the binding is targeting.</param>
        /// <param name="parameter">Not used.</param>
        /// <param name="culture">The culture information for the conversion.</param>
        /// <returns>A list of trimmed, non-empty aliases.</returns>
        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is not string text || string.IsNullOrWhiteSpace(text))
            {
                return new List<string>();
            }

            return text.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
        }
    }
}