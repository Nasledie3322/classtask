
public class Product
{
    public string Name { get; }
    public decimal Price { get; }
    public int Stock { get; set; }

    public Product(string name, decimal price, int stock)
    {
        Name = name;
        Price = price;
        Stock = stock;
    }
}

public class Order
{
    public Dictionary<Product, int> Items { get; private set; }

    public Order()
    {
        Items = new Dictionary<Product, int>();
    }

    public void AddProduct(Product product, int quantity)
    {
        if (product.Stock < quantity)
        {
            Console.WriteLine($"Недостаточно товара '{product.Name}' на складе.");
            return;
        }

        if (Items.ContainsKey(product))
        {
            Items[product] += quantity;
        }
        else
        {
            Items.Add(product, quantity);
        }

        product.Stock -= quantity;
    }

    public void RemoveProduct(Product product)
    {
        if (Items.ContainsKey(product))
        {
            product.Stock += Items[product];
            Items.Remove(product);
        }
        else
        {
            Console.WriteLine($"Товар '{product.Name}' не найден в заказе.");
        }
    }

    public decimal TotalPrice()
    {
        decimal total = 0;
        foreach (var item in Items)
        {
            total += item.Key.Price * item.Value;
        }
        return total;
    }

    public void PrintReceipt()
    {
        Console.WriteLine("Чек:");
        int totalQuantity = 0;

        foreach (var item in Items)
        {
            Console.WriteLine($"{item.Value} x {item.Key.Name} = {item.Key.Price * item.Value}");
            totalQuantity += item.Value;
        }

        Console.WriteLine($"Общее количество товаров: {totalQuantity}");
        Console.WriteLine($"Общая сумма: {TotalPrice()}");
    }

    public void ClearOrder()
    {
        foreach (var item in Items)
        {
            item.Key.Stock += item.Value;
        }
        Items.Clear();
    }
}
