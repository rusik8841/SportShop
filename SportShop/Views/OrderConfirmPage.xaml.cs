// Views/OrderConfirmPage.xaml.cs
using SportShop.Components;
using SportShop.Models;

namespace SportShop.Views
{
    public partial class OrderConfirmPage : ContentPage
    {
        private readonly Order _order;

        public OrderConfirmPage(Order order)
        {
            InitializeComponent();
            _order = order;
            LoadOrderDetails();

            headerControl.HomeTapped += (s, e) => Navigation.PushAsync(new HomePage());
            headerControl.CatalogTapped += (s, e) => Navigation.PushAsync(new CatalogPage());
            headerControl.CartTapped += (s, e) => Navigation.PushAsync(new CartPage());
            headerControl.LoginTapped += (s, e) => Navigation.PushAsync(new LoginPage());
            headerControl.RegisterTapped += (s, e) => Navigation.PushAsync(new RegisterPage());
        }

        private void LoadOrderDetails()
        {
            OrderIdLabel.Text = $"#{_order.Id}";
            OrderAmountLabel.Text = _order.TotalAmount.ToString("C");
            PaymentMethodLabel.Text = _order.PaymentMethod;
            OrderDateLabel.Text = _order.OrderDate.ToString("dd.MM.yyyy HH:mm");
            CustomerNameLabel.Text = _order.CustomerName;
            PhoneLabel.Text = _order.Phone;
            AddressLabel.Text = _order.DeliveryAddress;
        }

        private async void OnGoHomeClicked(object sender, EventArgs e)
        {
            await Navigation.PopToRootAsync();
        }

        private async void OnViewOrdersClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Информация", "Функция истории заказов в разработке", "OK");
        }
    }
}