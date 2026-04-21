using SportShop.Models;

namespace SportShop.Services
{
    public static class ProductService
    {
        public static List<Product> GetProducts()
        {
            return new List<Product>
            {
                // Все ссылки работают стабильно с Pixabay
                new Product(1, "Беговые кроссовки Nike", "Профессиональные кроссовки",
                    12000, "https://cdn.pixabay.com/photo/2017/02/02/08/13/shoes-2031685_960_720.jpg", "Обувь"),

                new Product(2, "Гантели разборные 5 кг", "Вес 5кг набор",
                    3500, "https://cdn.pixabay.com/photo/2016/09/02/16/04/dumbbell-1640256_960_720.jpg", "Инвентарь"),

                new Product(3, "Йога мат премиум", "Коврик для йоги",
                    2100, "https://cdn.pixabay.com/photo/2016/09/19/17/34/yoga-mat-1680428_960_720.jpg", "Аксессуары"),

                new Product(4, "Футбольный мяч Adidas", "Мяч FIFA Quality",
                    4000, "https://cdn.pixabay.com/photo/2018/01/21/18/31/football-3096542_960_720.jpg", "Игры"),

                new Product(5, "Горный велосипед", "Рама алюминий 21 скорость",
                    25000, "https://cdn.pixabay.com/photo/2017/09/01/12/02/bicycle-2703592_960_720.jpg", "Транспорт"),

                new Product(6, "Фитнес-браслет Xiaomi", "Мониторинг активности",
                    5500, "https://cdn.pixabay.com/photo/2016/11/22/20/08/fitbit-1850610_960_720.jpg", "Электроника")
            };
        }
    }
}