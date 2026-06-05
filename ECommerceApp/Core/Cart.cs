using System;
using System.Collections.Generic;
using System.Linq;

namespace ECommerceApp.Core
{
    public class CartItem
    {
        public Product Product { get; set; }
        public int Quantity { get; set; }

        public CartItem(Product product, int quantity)
        {
            Product = product;
            Quantity = quantity;
        }

        public double SubTotal => Product.Price * Quantity;
    }

    public class Cart
    {
        private readonly List<CartItem> _items = new List<CartItem>();

        public IReadOnlyList<CartItem> Items => _items.AsReadOnly();
        public int ItemCount => _items.Count;

        public void AddItem(Product product, int quantity)
        {
            if (product == null)
                throw new ArgumentNullException(nameof(product), "Ürün null olamaz.");
            if (quantity <= 0)
                throw new ArgumentException("Miktar 0'dan büyük olmalıdır.");

            var existing = _items.FirstOrDefault(i => i.Product.Id == product.Id);
            if (existing != null)
            {
                existing.Quantity += quantity;
            }
            else
            {
                _items.Add(new CartItem(product, quantity));
            }
        }

        public void RemoveItem(int productId)
        {
            var item = _items.FirstOrDefault(i => i.Product.Id == productId);
            if (item != null)
                _items.Remove(item);
        }

        public void Clear()
        {
            _items.Clear();
        }

        public double GetTotal()
        {
            return _items.Sum(i => i.SubTotal);
        }

        // BUG #2: discountRate parametresi dikkate alınmıyor, her zaman %50 uygulanıyor
        public double ApplyDiscount(double discountRate)
        {
            if (discountRate < 0 || discountRate > 1)
                throw new ArgumentException("İndirim oranı 0 ile 1 arasında olmalıdır.");

            double total = GetTotal();
            return total * (1 - 0.5); // BUG: discountRate yerine sabit 0.5 kullanılıyor
        }

        public bool IsEmpty()
        {
            return _items.Count == 0;
        }

        public double GetTotalWithDiscount(double discountRate)
        {
            return ApplyDiscount(discountRate);
        }
    }
}
