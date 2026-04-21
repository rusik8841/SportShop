// Components/HeaderControl.xaml.cs
namespace SportShop.Components
{
    public partial class HeaderControl : ContentView
    {
        public event EventHandler HomeTapped;
        public event EventHandler CatalogTapped;
        public event EventHandler CartTapped;
        public event EventHandler LoginTapped;
        public event EventHandler RegisterTapped;

        public HeaderControl()
        {
            InitializeComponent();
        }

        private void OnHomeTapped(object sender, TappedEventArgs e) => HomeTapped?.Invoke(this, e);
        private void OnCatalogTapped(object sender, TappedEventArgs e) => CatalogTapped?.Invoke(this, e);
        private void OnCartTapped(object sender, TappedEventArgs e) => CartTapped?.Invoke(this, e);
        private void OnLoginTapped(object sender, TappedEventArgs e) => LoginTapped?.Invoke(this, e);
        private void OnRegisterTapped(object sender, TappedEventArgs e) => RegisterTapped?.Invoke(this, e);
    }
}