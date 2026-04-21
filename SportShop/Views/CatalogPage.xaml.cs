// Views/CatalogPage.xaml.cs
using SportShop.Components;
using SportShop.Models;
using SportShop.Services;

namespace SportShop.Views
{
    public partial class CatalogPage : ContentPage
    {
        public List<Product> Products { get; private set; }

        public CatalogPage()
        {
            InitializeComponent();
            Products = ProductService.GetProducts();
            BindingContext = this;

            HeaderControl.HomeTapped += (s, e) => Navigation.PushAsync(new HomePage());
            HeaderControl.CatalogTapped += (s, e) => { };
            HeaderControl.CartTapped += (s, e) => Navigation.PushAsync(new CartPage());
            HeaderControl.LoginTapped += (s, e) => Navigation.PushAsync(new LoginPage());
            HeaderControl.RegisterTapped += (s, e) => Navigation.PushAsync(new RegisterPage());
        }

        private async void OnAddToCartClicked(object sender, EventArgs e)
        {
            var button = (Button)sender;
            var product = (Product)button.BindingContext;

            CartService.AddToCart(product);
            await DisplayAlert("Успешно", $"\"{product.Name}\" добавлен в корзину!", "OK");
        }
    }
}