// Models/Product.cs
using Microsoft.Maui.Controls;

namespace SportShop.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public int Quantity { get; set; } = 1;

        // Улучшенный метод загрузки изображения
        public ImageSource ProductImageSource => GetProductImage();

        private ImageSource GetProductImage()
        {
            try
            {
                if (!string.IsNullOrEmpty(ImageUrl) && ImageUrl.StartsWith("http"))
                {
                    return ImageSource.FromUri(new Uri(ImageUrl));
                }
            }
            catch
            {
                // Если ошибка — возвращаем заглушку
            }
            return null; // Заглушка появится по умолчанию
        }

        public Product(int id, string name, string desc, decimal price, string img, string cat)
        {
            Id = id;
            Name = name;
            Description = desc;
            Price = price;
            ImageUrl = img;
            Category = cat;
        }
    }
}