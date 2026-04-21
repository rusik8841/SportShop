using SportShop.Models;

namespace SportShop.Services
{
    public static class PaymentService
    {
        private static List<Order> _orders = new List<Order>();

        public static List<Order> Orders => _orders;

        public static async Task<bool> ProcessPayment(Order order)
        {
            // Имитация обработки платежа
            await Task.Delay(2000); // 2 секунды "обработки"

            // Валидация данных
            if (string.IsNullOrEmpty(order.CardNumber) || order.CardNumber.Length < 16)
            {
                return false;
            }

            if (order.TotalAmount <= 0)
            {
                return false;
            }

            // Успешная оплата
            order.Status = "Оплачено";
            _orders.Add(order);

            // Очистка корзины после оплаты
            CartService.ClearCart();

            return true;
        }

        public static string GetCardType(string cardNumber)
        {
            cardNumber = cardNumber.Replace(" ", "").Replace("-", "");

            if (string.IsNullOrEmpty(cardNumber) || cardNumber.Length < 4)
                return "Неизвестно";

            string firstDigit = cardNumber.Substring(0, 1);
            string firstTwoDigits = cardNumber.Substring(0, 2);
            string firstFourDigits = cardNumber.Substring(0, 4);

            // МИР (начинается с 2200-2204)
            if (int.TryParse(firstFourDigits, out int first4) && first4 >= 2200 && first4 <= 2204)
                return "МИР";

            // Visa (начинается с 4)
            if (firstDigit == "4")
                return "Visa";

            // Mastercard (начинается с 51-55 или 2221-2720)
            if (int.TryParse(firstTwoDigits, out int first2) && first2 >= 51 && first2 <= 55)
                return "Mastercard";

            if (int.TryParse(firstFourDigits, out int first4Mc) && first4Mc >= 2221 && first4Mc <= 2720)
                return "Mastercard";

            return "Другая";
        }
    }
}