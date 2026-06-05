using NUnit.Framework;
using System;
using ECommerceApp.Core;

namespace ECommerceApp.Tests.IntegrationTests
{
    // =====================================================================
    // INTEGRATION TEST + GRAY BOX TEST
    // Birden fazla bileşenin birlikte doğru çalışıp çalışmadığını test eder
    // =====================================================================
    [TestFixture]
    [Category("IntegrationTest")]
    public class OrderIntegrationTests
    {
        // ---------------------------------------------------------------
        // TC_024: INTEGRATION - Tam alışveriş akışı (ürün → sepet → sipariş)
        // Geçerli değer sınıfı, uçtan uca senaryo
        // ---------------------------------------------------------------
        [Test]
        [Description("Tam alışveriş akışı: ürün oluştur, sepete ekle, sipariş ver - hepsi entegre çalışmalı")]
        public void TC_024_FullShoppingFlow_ShouldCompleteSuccessfully()
        {
            // Arrange
            var product = new Product(101, "Akıllı Saat", 2500.0, 3, "Elektronik");
            var cart = new Cart();
            var orderService = new OrderService();

            // Act
            cart.AddItem(product, 1);
            double totalBeforeOrder = cart.GetTotal();
            var result = orderService.PlaceOrder(cart, "Deniz Ateş");

            // Assert - entegre kontroller
            Assert.That(result.Success, Is.True, "Sipariş başarısız.");
            Assert.That(result.TotalAmount, Is.EqualTo(2500.0).Within(0.01), "Sipariş tutarı yanlış.");
            Assert.That(product.Stock, Is.EqualTo(2), "Stok güncellenmedi.");
            Assert.That(cart.IsEmpty(), Is.True, "Sipariş sonrası sepet temizlenmedi.");
            Assert.That(result.OrderId, Is.Not.Null.And.Not.Empty, "Sipariş ID boş.");
        }

        // ---------------------------------------------------------------
        // TC_025: INTEGRATION - Çoklu ürün, çoklu sipariş senaryosu
        // ---------------------------------------------------------------
        [Test]
        [Description("Birden fazla ürün sepete eklenip sipariş verildiğinde tüm stoklar güncellenmeli")]
        public void TC_025_MultipleProducts_MultipleOrders_StockUpdatesCorrectly()
        {
            // Arrange
            var laptop = new Product(1, "Laptop", 20000.0, 5);
            var mouse = new Product(2, "Mouse", 300.0, 10);
            var cart = new Cart();
            var orderService = new OrderService();

            // İlk sipariş
            cart.AddItem(laptop, 2);
            cart.AddItem(mouse, 3);
            var result1 = orderService.PlaceOrder(cart, "Birinci Müşteri");

            // Assert sipariş 1
            Assert.That(result1.Success, Is.True);
            Assert.That(laptop.Stock, Is.EqualTo(3)); // 5 - 2 = 3
            Assert.That(mouse.Stock, Is.EqualTo(7));  // 10 - 3 = 7

            // İkinci sipariş
            cart.AddItem(laptop, 1);
            var result2 = orderService.PlaceOrder(cart, "İkinci Müşteri");

            Assert.That(result2.Success, Is.True);
            Assert.That(laptop.Stock, Is.EqualTo(2)); // 3 - 1 = 2

            // Sipariş geçmişi kontrolü
            Assert.That(orderService.GetTotalOrderCount(), Is.EqualTo(2));
        }

        // ---------------------------------------------------------------
        // TC_026: GRAY BOX - Stok azaldıkça sınır koşulları değişmeli
        // Son stok kalana kadar sipariş verilmesi
        // ---------------------------------------------------------------
        [Test]
        [Category("GrayBox")]
        [Description("Stok tükenene kadar sipariş verilebilmeli, stok bittikten sonra reddedilmeli")]
        public void TC_026_OrderUntilStockDepleted_LastOrderShouldFail()
        {
            var product = new Product(1, "Sınırlı Ürün", 500.0, 2);
            var orderService = new OrderService();

            // 1. sipariş - başarılı
            var cart1 = new Cart();
            cart1.AddItem(product, 1);
            var result1 = orderService.PlaceOrder(cart1, "Müşteri A");
            Assert.That(result1.Success, Is.True, "1. sipariş başarısız oldu.");
            Assert.That(product.Stock, Is.EqualTo(1));

            // 2. sipariş - başarılı (son stok)
            var cart2 = new Cart();
            cart2.AddItem(product, 1);
            var result2 = orderService.PlaceOrder(cart2, "Müşteri B");
            Assert.That(result2.Success, Is.True, "2. sipariş (son stok) başarısız oldu.");
            Assert.That(product.Stock, Is.EqualTo(0));

            // 3. sipariş - stok = 0, reddedilmeli
            // NOT: İkincil kontrol (stock < quantity: 0 < 1) sipariş reddediyor.
            // BUG #1 (stock < 0 yerine <= 0 olmalı) burada ikincil kontrol tarafından maskeleniyor.
            var cart3 = new Cart();
            cart3.AddItem(product, 1);
            var result3 = orderService.PlaceOrder(cart3, "Müşteri C");

            Assert.That(result3.Success, Is.False,
                "Stok = 0 iken sipariş reddedilmeli.");
        }

        // ---------------------------------------------------------------
        // TC_027: GRAY BOX - İndirim + Sipariş entegrasyon testi
        // BUG #2 entegre bağlamda da tespit edilmeli
        // ---------------------------------------------------------------
        [Test]
        [Category("GrayBox")]
        [Description("BEKLENEN BAŞARISIZ: İndirimli tutar hesaplaması PlaceOrderWithDiscount entegrasyon - BUG #2")]
        public void TC_027_DiscountIntegration_ShouldApplyCorrectRate()
        {
            var product = new Product(1, "Yazıcı", 2000.0, 5);
            var cart = new Cart();
            var orderService = new OrderService();

            cart.AddItem(product, 1); // 2000 TL

            // %10 indirim ile toplam 1800 TL bekleniyor
            double discountedTotal = cart.ApplyDiscount(0.10);
            double expected = 1800.0; // 2000 * (1 - 0.10)

            // BUG #2: Metot 2000 * (1 - 0.5) = 1000 döndürüyor
            Assert.That(discountedTotal, Is.EqualTo(expected).Within(0.01),
                $"Beklenen: {expected}, Gerçekleşen: {discountedTotal} — BUG #2 entegrasyonda da mevcut!");
        }

        // ---------------------------------------------------------------
        // TC_028: INTEGRATION - Sipariş geçmişi doğru güncellenmeli
        // ---------------------------------------------------------------
        [Test]
        [Description("Verilen siparişler OrderHistory listesine doğru şekilde eklenmeli")]
        public void TC_028_OrderHistory_ShouldTrackAllSuccessfulOrders()
        {
            var orderService = new OrderService();

            for (int i = 0; i < 3; i++)
            {
                var product = new Product(i + 1, $"Ürün{i + 1}", 500.0, 10);
                var cart = new Cart();
                cart.AddItem(product, 1);
                orderService.PlaceOrder(cart, $"Müşteri {i + 1}");
            }

            Assert.That(orderService.GetTotalOrderCount(), Is.EqualTo(3));
        }

        // ---------------------------------------------------------------
        // TC_029: GRAY BOX - Null sepet ile PlaceOrder çağrısı
        // ---------------------------------------------------------------
        [Test]
        [Category("GrayBox")]
        [Description("Null sepet gönderildiğinde sipariş başarısız olmalı, exception fırlatılmamalı")]
        public void TC_029_PlaceOrder_NullCart_ShouldReturnFailResult()
        {
            var orderService = new OrderService();

            var result = orderService.PlaceOrder(null!, "Test Kullanıcı");

            Assert.That(result.Success, Is.False);
        }

        // ---------------------------------------------------------------
        // TC_030: INTEGRATION - Ürün fiyat sıfır olduğunda sistem davranışı
        // Boundary Value Analysis: price = 0
        // ---------------------------------------------------------------
        [Test]
        [Description("0 TL fiyatlı ürün minimum sipariş tutarını karşılamaz, reddedilmeli")]
        public void TC_030_PlaceOrder_ZeroPriceProduct_ShouldFailMinimumCheck()
        {
            var product = new Product(1, "Ücretsiz Numune", 0.0, 100);
            var cart = new Cart();
            cart.AddItem(product, 5);

            var orderService = new OrderService();
            var result = orderService.PlaceOrder(cart, "Hakan Çelik");

            Assert.That(result.Success, Is.False,
                "0 TL'lik sipariş minimum tutar kontrolünde reddedilmeli.");
        }
    }
}
