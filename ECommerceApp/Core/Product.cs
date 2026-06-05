using System;

namespace ECommerceApp.Core
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }
        public int Stock { get; set; }
        public string Category { get; set; }

        public Product(int id, string name, double price, int stock, string category = "Genel")
        {
            if (price < 0)
                throw new ArgumentException("Ürün fiyatı negatif olamaz.");
            if (stock < 0)
                throw new ArgumentException("Stok miktarı negatif olamaz.");

            Id = id;
            Name = name;
            Price = price;
            Stock = stock;
            Category = category;
        }

        public bool IsAvailable()
        {
            return Stock > 0;
        }

        public override string ToString()
        {
            return $"[{Id}] {Name} - {Price:F2} TL (Stok: {Stock})";
        }
    }
}
