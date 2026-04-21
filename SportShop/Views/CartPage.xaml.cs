using SportShop.Models;
using SportShop.Services;

namespace SportShop.Views
{
    public partial class CartPage : ContentPage
    {
        public List<Product> CartItems { get; private set; }

        public CartPage()
        {
            InitializeComponent();
            LoadCart();

            headerControl.HomeTapped += (s, e) => Navigation.PushAsync(new HomePage());
            headerControl.CatalogTapped += (s, e) => Navigation.PushAsync(new CatalogPage());
            headerControl.CartTapped += (s, e) => { };
            headerControl.LoginTapped += (s, e) => Navigation.PushAsync(new LoginPage());
            headerControl.RegisterTapped += (s, e) => Navigation.PushAsync(new RegisterPage());
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            LoadCart();
        }

        private void LoadCart()
        {
            CartItems = new List<Product>(CartService.CartItems);
            BindingContext = this;

            EmptyCartLabel.IsVisible = CartItems.Count == 0;
            TotalLabel.Text = CartService.TotalPrice.ToString("C");
            CheckoutButton.IsEnabled = CartItems.Count > 0;
        }

        private async void OnRemoveClicked(object sender, EventArgs e)
        {
            var button = (Button)sender;
            var product = (Product)button.BindingContext;

            CartService.RemoveFromCart(product.Id);
            LoadCart();
        }

        // ✅ ЭТОТ МЕТОД ДОЛЖЕН БЫТЬ!
        private async void OnCheckoutClicked(object sender, EventArgs e)
        {
            if (CartService.CartCount == 0)
            {
                await DisplayAlert("Внимание", "Корзина пуста! Добавьте товары.", "OK");
                return;
            }

            await Navigation.PushAsync(new PaymentPage());
        }
    }
}