using GameEngine.GameData;
using System.Globalization;

namespace GameDatabaseEditor
{
    /// <summary>
    /// Maps between an object id and the <c>IIdentifiable</c> object it refers to, so a
    /// Picker can bind its SelectedItem to an int id property while displaying objects.
    /// Used as a SingleBinding converter on Picker.SelectedItem: the bound value is the
    /// id, and the candidate collection is read live from the target Picker passed as
    /// ConverterParameter. Reading the collection at conversion time (instead of feeding
    /// it through a second binding) avoids compiled-MultiBinding staleness when the
    /// database replaces its collections on load.
    /// </summary>
    public class IdToObjectConverter : IValueConverter
    {
        /// <summary>
        /// Converts an object id into the matching object from the target Picker's items.
        /// </summary>
        /// <param name="value">The object id to look up.</param>
        /// <param name="targetType">The type the binding is targeting.</param>
        /// <param name="parameter">The target <see cref="Picker"/> whose ItemsSource holds
        /// the candidates.</param>
        /// <param name="culture">The culture information for the conversion.</param>
        /// <returns>The matching object, or null if no match was found.</returns>
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is not int objectId || objectId <= -2)
            {
                return null;
            }

            var itemsSource = (parameter as Picker)?.ItemsSource;
            if (itemsSource is not IEnumerable<IIdentifiable> identifiables)
            {
                return null;
            }

            return identifiables.FirstOrDefault(item => item.Id == objectId);
        }

        /// <summary>
        /// Converts a selected object back into its id.
        /// </summary>
        /// <param name="value">The selected object, or null when nothing is selected.</param>
        /// <param name="targetType">The type the binding is targeting.</param>
        /// <param name="parameter">Not used.</param>
        /// <param name="culture">The culture information for the conversion.</param>
        /// <returns>The object's id, or null when nothing is selected.</returns>
        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return value is IIdentifiable identifiable ? identifiable.Id : null;
        }
    }
}
