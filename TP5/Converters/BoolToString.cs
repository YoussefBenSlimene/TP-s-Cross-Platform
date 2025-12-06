using System;
using System.Globalization;
using FlashScore.ViewModel;
using Microsoft.Maui.Controls;

namespace FlashScore.Converters
{
    public class GoalsToColorConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            var match = value as MatchVM;
            if (match == null) return Colors.Black;

            if (match.GoalsA > match.GoalsB)
                return Colors.Green;
            else if (match.GoalsA < match.GoalsB)
                return Colors.Red;

            return Colors.Gray;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }

    }
}
