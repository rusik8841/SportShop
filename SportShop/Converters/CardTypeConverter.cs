using Microsoft.Maui.Controls;
using SportShop.Services;
using System.Globalization;

namespace SportShop.Converters
{
    public class CardTypeConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string cardNumber)
            {
                string cardType = PaymentService.GetCardType(cardNumber);

                return cardType switch
                {
                    "МИР" => "🇷🇺 МИР",
                    "Visa" => "💙 Visa",
                    "Mastercard" => "🔴 Mastercard",
                    _ => "💳 Карта"
                };
            }
            return "💳 Карта";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}