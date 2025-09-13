

public class Program
{
    public static void Main()
    {
        Product laptop = new Product("Ноутбук", 50000, 5);
        Product mouse = new Product("Мышка", 1500, 10);
        Product book = new Product("Книга", 800, 20);
        Product tshirt = new Product("Футболка", 1200, 15);
        Product kettle = new Product("Чайник", 2500, 7);

        Console.WriteLine("Все товары:");
        List<Product> products = new List<Product> { laptop, mouse, book, tshirt, kettle };
        foreach (var product in products)
        {
            Console.WriteLine($"{product.Name} - Цена: {product.Price}, В наличии: {product.Stock}");
        }
        Console.WriteLine();

        Order order = new Order();
        order.AddProduct(laptop, 1);
        order.AddProduct(mouse, 2);
        order.AddProduct(book, 1);

        order.RemoveProduct(mouse);

        order.PrintReceipt();
    }
}
