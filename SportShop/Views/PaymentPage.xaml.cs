using SportShop.Models;
using SportShop.Services;
using Microsoft.Maui.Graphics;

namespace SportShop.Views
{
    public partial class PaymentPage : ContentPage
    {
        private string _selectedCardType = "МИР";

        public PaymentPage()
        {
            InitializeComponent();
            LoadOrderSummary();

            headerControl.HomeTapped += (s, e) => Navigation.PushAsync(new HomePage());
            headerControl.CatalogTapped += (s, e) => Navigation.PushAsync(new CatalogPage());
            headerControl.CartTapped += (s, e) => Navigation.PushAsync(new CartPage());
            headerControl.LoginTapped += (s, e) => Navigation.PushAsync(new LoginPage());
            headerControl.RegisterTapped += (s, e) => Navigation.PushAsync(new RegisterPage());
        }

        private void LoadOrderSummary()
        {
            TotalAmountLabel.Text = CartService.TotalPrice.ToString("C");
        }

        private void OnMirCardTapped(object sender, TappedEventArgs e)
        {
            _selectedCardType = "МИР";
            UpdateCardSelection();
            CardNumberEntry.Text = "2200 ";
        }

        private void OnVisaCardTapped(object sender, TappedEventArgs e)
        {
            _selectedCardType = "Visa";
            UpdateCardSelection();
            CardNumberEntry.Text = "4";
        }

        private void OnMastercardTapped(object sender, TappedEventArgs e)
        {
            _selectedCardType = "Mastercard";
            UpdateCardSelection();
            CardNumberEntry.Text = "51";
        }

        private void UpdateCardSelection()
        {
            // ✅ ИСПОЛЬЗУЕМ Color.FromHex() ВМЕСТО СТРОКИ
            MirCardFrame.BackgroundColor = _selectedCardType == "МИР" ? Color.FromHex("#FFC0CB") : Color.FromHex("#F5F5F5");
            VisaCardFrame.BackgroundColor = _selectedCardType == "Visa" ? Color.FromHex("#FFC0CB") : Color.FromHex("#F5F5F5");
            MastercardFrame.BackgroundColor = _selectedCardType == "Mastercard" ? Color.FromHex("#FFC0CB") : Color.FromHex("#F5F5F5");

            MirCardFrame.HasShadow = _selectedCardType == "МИР";
            VisaCardFrame.HasShadow = _selectedCardType == "Visa";
            MastercardFrame.HasShadow = _selectedCardType == "Mastercard";
        }

        private void OnCardNumberChanged(object sender, TextChangedEventArgs e)
        {
            string cardNumber = CardNumberEntry.Text.Replace(" ", "");
            string cardType = PaymentService.GetCardType(cardNumber);
            CardTypeLabel.Text = cardType != "Неизвестно" ? $"Тип карты: {cardType}" : "";
        }

        private async void OnPayClicked(object sender, EventArgs e)
        {
            // Валидация
            if (string.IsNullOrEmpty(CardNumberEntry.Text) || CardNumberEntry.Text.Replace(" ", "").Length < 16)
            {
                await DisplayAlert("Ошибка", "Введите корректный номер карты", "OK");
                return;
            }

            if (string.IsNullOrEmpty(ExpiryEntry.Text))
            {
                await DisplayAlert("Ошибка", "Введите срок действия карты", "OK");
                return;
            }

            if (string.IsNullOrEmpty(CvvEntry.Text) || CvvEntry.Text.Length < 3)
            {
                await DisplayAlert("Ошибка", "Введите CVV код", "OK");
                return;
            }

            if (string.IsNullOrEmpty(NameEntry.Text))
            {
                await DisplayAlert("Ошибка", "Введите ФИО получателя", "OK");
                return;
            }

            if (string.IsNullOrEmpty(PhoneEntry.Text))
            {
                await DisplayAlert("Ошибка", "Введите номер телефона", "OK");
                return;
            }

            if (string.IsNullOrEmpty(AddressEditor.Text))
            {
                await DisplayAlert("Ошибка", "Введите адрес доставки", "OK");
                return;
            }

            // Показываем индикатор загрузки
            LoadingIndicator.IsRunning = true;
            LoadingIndicator.IsVisible = true;
            PayButton.IsEnabled = false;

            try
            {
                // Создаём заказ
                var order = new Order
                {
                    Items = new List<Product>(CartService.CartItems),
                    TotalAmount = CartService.TotalPrice,
                    PaymentMethod = _selectedCardType,
                    CardNumber = CardNumberEntry.Text,
                    CustomerName = NameEntry.Text,
                    Phone = PhoneEntry.Text,
                    DeliveryAddress = AddressEditor.Text
                };

                // Обрабатываем платеж
                bool success = await PaymentService.ProcessPayment(order);

                LoadingIndicator.IsRunning = false;
                LoadingIndicator.IsVisible = false;
                PayButton.IsEnabled = true;

                if (success)
                {
                    await DisplayAlert("Успешно!", $"Заказ #{order.Id} оплачен!\nСумма: {order.TotalAmount:C}", "OK");
                    await Navigation.PushAsync(new OrderConfirmPage(order));
                }
                else
                {
                    await DisplayAlert("Ошибка", "Не удалось обработать платеж", "OK");
                }
            }
            catch (Exception ex)
            {
                LoadingIndicator.IsRunning = false;
                LoadingIndicator.IsVisible = false;
                PayButton.IsEnabled = true;
                await DisplayAlert("Ошибка", $"Произошла ошибка: {ex.Message}", "OK");
            }
        }
    }
}