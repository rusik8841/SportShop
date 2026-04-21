// Views/LoginPage.xaml.cs
using SportShop.Components;

namespace SportShop.Views
{
    public partial class LoginPage : ContentPage
    {
        public LoginPage()
        {
            InitializeComponent();

            HeaderControl.HomeTapped += (s, e) => Navigation.PushAsync(new HomePage());
            HeaderControl.CatalogTapped += (s, e) => Navigation.PushAsync(new CatalogPage());
            HeaderControl.CartTapped += (s, e) => Navigation.PushAsync(new CartPage());
            HeaderControl.LoginTapped += (s, e) => { };
            HeaderControl.RegisterTapped += (s, e) => Navigation.PushAsync(new RegisterPage());
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(EmailEntry.Text) || string.IsNullOrEmpty(PasswordEntry.Text))
            {
                await DisplayAlert("Ошибка", "Заполните все поля!", "OK");
                return;
            }

            await DisplayAlert("Успешно", "Вы успешно вошли!", "OK");
            await Navigation.PushAsync(new HomePage());
        }

        private async void OnRegisterTapped(object sender, TappedEventArgs e)
        {
            await Navigation.PushAsync(new RegisterPage());
        }
    }
}