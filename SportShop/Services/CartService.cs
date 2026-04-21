using SportShop.Models;

namespace SportShop.Services
{
    public class CartService
    {
        private static List<Product> _cartItems = new List<Product>();

        public static List<Product> CartItems => _cartItems;

        public static int CartCount => _cartItems.Sum(p => p.Quantity);

        public static decimal TotalPrice => _cartItems.Sum(p => p.Price * p.Quantity);

        public static void AddToCart(Product product)
        {
            var existingItem = _cartItems.FirstOrDefault(p => p.Id == product.Id);
            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                _cartItems.Add(new Product(product.Id, product.Name, product.Description,
                    product.Price, product.ImageUrl, product.Category)
                { Quantity = 1 });
            }
        }

        public static void RemoveFromCart(int productId)
        {
            var item = _cartItems.FirstOrDefault(p => p.Id == productId);
            if (item != null)
            {
                _cartItems.Remove(item);
            }
        }

        public static void ClearCart()
        {
            _cartItems.Clear();
        }
    }
}