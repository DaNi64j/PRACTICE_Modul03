using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public double Price { get; set; }
}

public class Order
{
    private readonly List<Product> _products;

    public Order()
    {
        _products = new List<Product>();
    }
    
    public void AddProduct(Product product)
    {
        _products.Add(product);
    }

    // Метод для расчета суммы заказа.
    public double GetSubtotal()
    {
        return _products.Sum(p => p.Price);
    }
}