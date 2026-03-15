using System.Globalization;


namespace POSChatGPT.Converters
{
    public class BottomIndexToColorConverter : IValueConverter
    {
        public Color SelectedColor { get; set; } = Color.FromArgb("#6EAF21");
        public Color NormalColor { get; set; } = Color.FromArgb("#86C232");

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int selectedIndex &&
                parameter is string parameterText &&
                int.TryParse(parameterText, out int currentIndex))
            {
                return selectedIndex == currentIndex ? SelectedColor : NormalColor;
            }

            return NormalColor;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
