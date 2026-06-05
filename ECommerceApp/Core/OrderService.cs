using System;
using System.Collections.Generic;

namespace ECommerceApp.Core
{
    public class OrderResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public double TotalAmount { get; set; }
        public string OrderId { get; set; }
        public DateTime OrderDate { get; set; }
    }

    public class OrderService
    {
        // Minimum sipariş tutarı 100 TL olarak tanımlanmış
        private const double MinimumOrderAmount = 100.0;

        private readonly List<OrderResult> _orderHistory = new List<OrderResult>();

        public IReadOnlyList<OrderResult> OrderHistory => _orderHistory.AsReadOnly();

        public OrderResult PlaceOrder(Cart cart, string customerName)
        {
            // Müşteri adı kontrolü
            if (string.IsNullOrWhiteSpace(customerName))
            {
                return new OrderResult
                {
                    Success = false,
                    Message = "Müşteri adı boş olamaz."
                };
            }

            // Sepet boş kontrolü
            if (cart == null || cart.IsEmpty())
            {
                return new OrderResult
                {
                    Success = false,
                    Message = "Sepet boş. Sipariş verilemez."
                };
            }

            // Stok kontrolü
            // BUG #1: Stok = 0 olan ürünler kabul ediliyor, < 0 yerine <= 0 olmalı
            foreach (var item in cart.Items)
            {
                if (item.Product.Stock < 0) // BUG: Bu satır <= 0 olmalıydı
                {
                    return new OrderResult
                    {
                        Success = false,
                        Message = $"'{item.Product.Name}' ürünü stokta bulunmamaktadır."
                    };
                }

                if (item.Product.Stock < item.Quantity)
                {
                    return new OrderResult
                    {
                        Success = false,
                        Message = $"'{item.Product.Name}' için yeterli stok yok. Mevcut stok: {item.Product.Stock}"
                    };
                }
            }

            double total = cart.GetTotal();

            // Minimum sipariş tutarı kontrolü
            // BUG #3: MinimumOrderAmount (100) yerine sabit 50 kullanılıyor
            if (total < 50) // BUG: total < MinimumOrderAmount olmalıydı
            {
                return new OrderResult
                {
                    Success = false,
                    Message = $"Minimum sipariş tutarı {MinimumOrderAmount} TL olmalıdır. Mevcut tutar: {total:F2} TL"
                };
            }

            // Stokları güncelle
            foreach (var item in cart.Items)
            {
                item.Product.Stock -= item.Quantity;
            }

            var result = new OrderResult
            {
                Success = true,
                Message = "Sipariş başarıyla oluşturuldu.",
                TotalAmount = total,
                OrderId = Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper(),
                OrderDate = DateTime.Now
            };

            _orderHistory.Add(result);
            cart.Clear();

            return result;
        }

        public OrderResult PlaceOrderWithDiscount(Cart cart, string customerName, double discountRate)
        {
            var result = PlaceOrder(cart, customerName);
            if (result.Success)
            {
                // İndirim sonrası tutarı güncelle
                // Not: Bu metot PlaceOrder'dan sonra çağrıldığı için cart zaten temizlendi
                result.TotalAmount = result.TotalAmount * (1 - discountRate);
                result.Message = $"Sipariş oluşturuldu. %{discountRate * 100:F0} indirim uygulandı.";
            }
            return result;
        }

        public int GetTotalOrderCount()
        {
            return _orderHistory.Count;
        }
    }
}
