using System;
using ECommerceApp.Core;

namespace ECommerceApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== E-Ticaret Sistemi ===\n");

            // Ürünler oluştur
            var laptop = new Product(1, "Laptop", 15000.00, 5, "Elektronik");
            var mouse = new Product(2, "Mouse", 250.00, 20, "Aksesuar");
            var keyboard = new Product(3, "Klavye", 500.00, 0, "Aksesuar");

            Console.WriteLine("Mevcut Ürünler:");
            Console.WriteLine(laptop);
            Console.WriteLine(mouse);
            Console.WriteLine(keyboard);
            Console.WriteLine();

            // Sepet oluştur ve ürün ekle
            var cart = new Cart();
            cart.AddItem(laptop, 1);
            cart.AddItem(mouse, 2);

            Console.WriteLine($"Sepet Toplamı: {cart.GetTotal():F2} TL");
            Console.WriteLine($"İndirimli Tutar (%20): {cart.ApplyDiscount(0.20):F2} TL");
            Console.WriteLine();

            // Sipariş ver
            var orderService = new OrderService();
            var result = orderService.PlaceOrder(cart, "Ahmet Yılmaz");

            Console.WriteLine($"Sipariş Durumu: {(result.Success ? "BAŞARILI" : "BAŞARISIZ")}");
            Console.WriteLine($"Mesaj: {result.Message}");
            if (result.Success)
                Console.WriteLine($"Sipariş No: {result.OrderId} | Tutar: {result.TotalAmount:F2} TL");

            Console.WriteLine("\nProgram tamamlandı.");
        }
    }
}
