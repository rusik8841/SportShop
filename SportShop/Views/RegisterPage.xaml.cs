// Views/RegisterPage.xaml.cs
using SportShop.Components;

namespace SportShop.Views
{
    public partial class RegisterPage : ContentPage
    {
        public RegisterPage()
        {
            InitializeComponent();

            HeaderControl.HomeTapped += (s, e) => Navigation.PushAsync(new HomePage());
            HeaderControl.CatalogTapped += (s, e) => Navigation.PushAsync(new CatalogPage());
            HeaderControl.CartTapped += (s, e) => Navigation.PushAsync(new CartPage());
            HeaderControl.LoginTapped += (s, e) => Navigation.PushAsync(new LoginPage());
            HeaderControl.RegisterTapped += (s, e) => { };
        }

        private async void OnRegisterClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(NameEntry.Text) || string.IsNullOrEmpty(EmailEntry.Text) ||
                string.IsNullOrEmpty(PasswordEntry.Text) || string.IsNullOrEmpty(ConfirmPasswordEntry.Text))
            {
                await DisplayAlert("Ошибка", "Заполните все поля!", "OK");
                return;
            }

            if (PasswordEntry.Text != ConfirmPasswordEntry.Text)
            {
                await DisplayAlert("Ошибка", "Пароли не совпадают!", "OK");
                return;
            }

            await DisplayAlert("Успешно", "Регистрация завершена!", "OK");
            await Navigation.PushAsync(new LoginPage());
        }

        private async void OnLoginTapped(object sender, TappedEventArgs e)
        {
            await Navigation.PushAsync(new LoginPage());
        }
    }
}