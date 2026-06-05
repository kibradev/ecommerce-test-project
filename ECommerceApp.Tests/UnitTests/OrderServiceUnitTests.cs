using NUnit.Framework;
using System;
using ECommerceApp.Core;

namespace ECommerceApp.Tests.UnitTests
{
    // =====================================================================
    // UNIT TEST (WHITE BOX) + BLACK BOX - OrderService Testleri
    // Teknik: Equivalence Partitioning + Boundary Value Analysis
    // =====================================================================
    [TestFixture]
    [Category("UnitTest")]
    public class OrderServiceUnitTests
    {
        private OrderService _orderService;
        private Cart _cart;

        [SetUp]
        public void Setup()
        {
            _orderService = new OrderService();
            _cart = new Cart();
        }

        // ---------------------------------------------------------------
        // TC_013: BLACK BOX - Normal başarılı sipariş senaryosu
        // Equivalence Partitioning: Geçerli değerler sınıfı
        // ---------------------------------------------------------------
        [Test]
        [Category("BlackBox")]
        [Description("Yeterli stok ve minimum tutar karşılandığında sipariş başarılı olmalı")]
        public void TC_013_PlaceOrder_ValidOrder_ShouldSucceed()
        {
            var product = new Product(1, "Laptop", 15000.0, 5);
            _cart.AddItem(product, 1);

            var result = _orderService.PlaceOrder(_cart, "Emre Kaya");

            Assert.That(result.Success, Is.True);
            Assert.That(result.TotalAmount, Is.EqualTo(15000.0).Within(0.01));
        }

        // ---------------------------------------------------------------
        // TC_014: BLACK BOX - Boş müşteri adı ile sipariş reddedilmeli
        // Equivalence Partitioning: Geçersiz değer (boş string)
        // ---------------------------------------------------------------
        [Test]
        [Category("BlackBox")]
        [Description("Boş müşteri adı ile sipariş verilemez")]
        public void TC_014_PlaceOrder_EmptyCustomerName_ShouldFail()
        {
            var product = new Product(1, "Mouse", 500.0, 10);
            _cart.AddItem(product, 1);

            var result = _orderService.PlaceOrder(_cart, "");

            Assert.That(result.Success, Is.False);
            Assert.That(result.Message, Does.Contain("boş olamaz"));
        }

        // ---------------------------------------------------------------
        // TC_015: BLACK BOX - Boş sepet ile sipariş reddedilmeli
        // ---------------------------------------------------------------
        [Test]
        [Category("BlackBox")]
        [Description("Boş sepet ile sipariş verilemez")]
        public void TC_015_PlaceOrder_EmptyCart_ShouldFail()
        {
            var result = _orderService.PlaceOrder(_cart, "Ali Veli");

            Assert.That(result.Success, Is.False);
            Assert.That(result.Message, Does.Contain("boş"));
        }

        // ---------------------------------------------------------------
        // TC_016: WHITE BOX - Stok = 0 olan ürün ile sipariş reddedilmeli
        // BUG TESPİTİ: Stock < 0 kontrolü Stock = 0 durumunu kaçırıyor
        // Boundary Value Analysis: Sınır değer stock = 0
        // ---------------------------------------------------------------
        [Test]
        [Category("WhiteBox")]
        [Description("Stok = 0 olan ürünle sipariş verilemez - BUG #1 (latent)")]
        public void TC_016_PlaceOrder_StockZero_ShouldFail()
        {
            // Stock = 0 → BVA sınır değeri, sipariş reddedilmeli
            var product = new Product(1, "Klavye", 500.0, 0);
            _cart.AddItem(product, 1);

            var result = _orderService.PlaceOrder(_cart, "Ahmet Demir");

            // NOT (White Box bulgusu): BUG #1 burada latent (gizli) durumdadır.
            // Birincil kontrol (stock < 0): 0 < 0 = false → BUG devreye girmiyor.
            // İkincil kontrol (stock < quantity): 0 < 1 = true → sipariş reddediliyor.
            // Test doğru sonucu veriyor ancak birincil kontrol hatalı kalmaya devam ediyor.
            Assert.That(result.Success, Is.False,
                "Stok = 0 ile sipariş reddedilmeli (ikincil kontrol tarafından yakalanıyor).");
        }

        // ---------------------------------------------------------------
        // TC_017: Boundary Value Analysis - Stok = 1 (minimum geçerli stok)
        // ---------------------------------------------------------------
        [Test]
        [Category("WhiteBox")]
        [Description("Stok = 1 iken 1 adet sipariş verilmesi başarılı olmalı")]
        public void TC_017_PlaceOrder_StockOne_OrderQuantityOne_ShouldSucceed()
        {
            var product = new Product(1, "Ürün", 200.0, 1);
            _cart.AddItem(product, 1);

            var result = _orderService.PlaceOrder(_cart, "Test Kullanıcı");

            Assert.That(result.Success, Is.True);
        }

        // ---------------------------------------------------------------
        // TC_018: BLACK BOX - Stoktan fazla sipariş verilmesi reddedilmeli
        // Equivalence Partitioning: Geçersiz değer (quantity > stock)
        // ---------------------------------------------------------------
        [Test]
        [Category("BlackBox")]
        [Description("Stoktan fazla miktar sipariş edilemez")]
        public void TC_018_PlaceOrder_QuantityExceedsStock_ShouldFail()
        {
            var product = new Product(1, "Telefon", 8000.0, 2);
            _cart.AddItem(product, 5); // 5 adet isteniyor, 2 adet var

            var result = _orderService.PlaceOrder(_cart, "Zeynep Arslan");

            Assert.That(result.Success, Is.False);
            Assert.That(result.Message, Does.Contain("yeterli stok"));
        }

        // ---------------------------------------------------------------
        // TC_019: BLACK BOX - Minimum sipariş tutarının altında sipariş reddedilmeli
        // BUG TESPİTİ: 50-99 TL arası siparişler kabul ediliyor (100 TL olmalı)
        // Boundary Value Analysis: total = 75 TL (100 TL'nin altında)
        // ---------------------------------------------------------------
        [Test]
        [Category("BlackBox")]
        [Description("BEKLENEN BAŞARISIZ: 75 TL'lik sipariş min. tutarı (100 TL) karşılamadığı için reddedilmeli - BUG #3")]
        public void TC_019_PlaceOrder_BelowMinimumAmount_75TL_ShouldFail()
        {
            var product = new Product(1, "Defter", 75.0, 10);
            _cart.AddItem(product, 1); // Toplam: 75 TL

            var result = _orderService.PlaceOrder(_cart, "Fatma Şahin");

            // BUG #3: 75 TL, 50 TL kontrolünü geçiyor, kabul ediliyor
            // Gerçekte 100 TL'nin altı olduğundan reddedilmeli
            Assert.That(result.Success, Is.False,
                "75 TL'lik sipariş min. tutarı (100 TL) karşılamıyor ancak kabul edildi - BUG #3!");
        }

        // ---------------------------------------------------------------
        // TC_020: Boundary Value Analysis - Minimum tutar sınır değeri (tam 100 TL)
        // BUG TESPİTİ: 100 TL sipariş kabul ediliyor (doğru davranış), ama bu hatalı
        //               mantık nedeniyle değil, 100 > 50 olduğu için
        // ---------------------------------------------------------------
        [Test]
        [Category("BlackBox")]
        [Description("100 TL'lik sipariş minimum tutarı tam karşılıyor, kabul edilmeli")]
        public void TC_020_PlaceOrder_ExactMinimumAmount_100TL_ShouldSucceed()
        {
            var product = new Product(1, "Kitap Seti", 100.0, 10);
            _cart.AddItem(product, 1); // Toplam: 100 TL

            var result = _orderService.PlaceOrder(_cart, "Murat Yıldız");

            Assert.That(result.Success, Is.True);
        }

        // ---------------------------------------------------------------
        // TC_021: Boundary Value Analysis - 49 TL sipariş her iki kontrolde de reddedilmeli
        // ---------------------------------------------------------------
        [Test]
        [Category("BlackBox")]
        [Description("49 TL'lik sipariş her iki kontrol eşiğinin de altında, reddedilmeli")]
        public void TC_021_PlaceOrder_Amount49TL_ShouldFail()
        {
            var product = new Product(1, "Kalem", 49.0, 100);
            _cart.AddItem(product, 1); // 49 TL

            var result = _orderService.PlaceOrder(_cart, "Cansu Er");

            Assert.That(result.Success, Is.False);
            Assert.That(result.Message, Does.Contain("Minimum sipariş"));
        }

        // ---------------------------------------------------------------
        // TC_022: WHITE BOX - Sipariş sonrası stok güncellenmeli
        // ---------------------------------------------------------------
        [Test]
        [Category("WhiteBox")]
        [Description("Başarılı sipariş sonrası ürün stoğu azaltılmalı")]
        public void TC_022_PlaceOrder_Success_ShouldDecreaseStock()
        {
            var product = new Product(1, "Tablet", 3000.0, 5);
            _cart.AddItem(product, 2);

            _orderService.PlaceOrder(_cart, "Selin Kara");

            Assert.That(product.Stock, Is.EqualTo(3)); // 5 - 2 = 3
        }

        // ---------------------------------------------------------------
        // TC_023: WHITE BOX - Sipariş sonrası sepet temizlenmeli
        // ---------------------------------------------------------------
        [Test]
        [Category("WhiteBox")]
        [Description("Başarılı sipariş sonrası sepet boşaltılmalı")]
        public void TC_023_PlaceOrder_Success_ShouldClearCart()
        {
            var product = new Product(1, "Kulaklık", 500.0, 10);
            _cart.AddItem(product, 1);

            _orderService.PlaceOrder(_cart, "Burak Öz");

            Assert.That(_cart.IsEmpty(), Is.True);
        }
    }
}
