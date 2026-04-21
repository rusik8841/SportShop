// Views/HomePage.xaml.cs
using SportShop.Components;

namespace SportShop.Views
{
    public partial class HomePage : ContentPage
    {
        public HomePage()
        {
            InitializeComponent();

            HeaderControl.HomeTapped += OnHomeTapped;
            HeaderControl.CatalogTapped += OnCatalogTapped;
            HeaderControl.CartTapped += OnCartTapped;
            HeaderControl.LoginTapped += OnLoginTapped;
            HeaderControl.RegisterTapped += OnRegisterTapped;
        }

        private void OnHomeTapped(object sender, EventArgs e) => Navigation.PushAsync(new HomePage());
        private void OnCatalogTapped(object sender, EventArgs e) => Navigation.PushAsync(new CatalogPage());
        private void OnCartTapped(object sender, EventArgs e) => Navigation.PushAsync(new CartPage());
        private void OnLoginTapped(object sender, EventArgs e) => Navigation.PushAsync(new LoginPage());
        private void OnRegisterTapped(object sender, EventArgs e) => Navigation.PushAsync(new RegisterPage());

        private async void OnGoToCatalogClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new CatalogPage());
        }
    }
}