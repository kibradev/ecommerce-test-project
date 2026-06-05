using NUnit.Framework;
using System;
using ECommerceApp.Core;

namespace ECommerceApp.Tests.UnitTests
{
    // =====================================================================
    // UNIT TEST (WHITE BOX) - Cart Sınıfı Testleri
    // Teknik: Equivalence Partitioning + Boundary Value Analysis
    // =====================================================================
    [TestFixture]
    [Category("UnitTest")]
    [Category("WhiteBox")]
    public class CartUnitTests
    {
        private Cart _cart;
        private Product _product1;
        private Product _product2;

        [SetUp]
        public void Setup()
        {
            _cart = new Cart();
            _product1 = new Product(1, "Laptop", 15000.00, 10, "Elektronik");
            _product2 = new Product(2, "Mouse", 250.00, 20, "Aksesuar");
        }

        // ---------------------------------------------------------------
        // TC_001: Equivalence Partitioning - Geçerli miktar ile ürün ekleme
        // Sınıf: Geçerli değerler (quantity > 0)
        // ---------------------------------------------------------------
        [Test]
        [Description("Geçerli miktar ile sepete ürün eklenmeli")]
        public void TC_001_AddItem_ValidQuantity_ShouldAddToCart()
        {
            _cart.AddItem(_product1, 2);

            Assert.That(_cart.ItemCount, Is.EqualTo(1));
            Assert.That(_cart.Items[0].Quantity, Is.EqualTo(2));
        }

        // ---------------------------------------------------------------
        // TC_002: Boundary Value Analysis - Sınır değer: quantity = 1 (minimum geçerli)
        // ---------------------------------------------------------------
        [Test]
        [Description("Minimum geçerli miktar (1) ile ürün eklenebilmeli")]
        public void TC_002_AddItem_BoundaryMin_QuantityOne_ShouldSucceed()
        {
            _cart.AddItem(_product1, 1);

            Assert.That(_cart.Items[0].Quantity, Is.EqualTo(1));
        }

        // ---------------------------------------------------------------
        // TC_003: Equivalence Partitioning - Geçersiz miktar (0)
        // Sınıf: Geçersiz değerler (quantity <= 0)
        // ---------------------------------------------------------------
        [Test]
        [Description("Sıfır miktar ile ürün eklenmeye çalışılırsa exception fırlatılmalı")]
        public void TC_003_AddItem_ZeroQuantity_ShouldThrowException()
        {
            Assert.Throws<ArgumentException>(() => _cart.AddItem(_product1, 0));
        }

        // ---------------------------------------------------------------
        // TC_004: Equivalence Partitioning - Geçersiz miktar (negatif)
        // ---------------------------------------------------------------
        [Test]
        [Description("Negatif miktar ile ürün eklenmeye çalışılırsa exception fırlatılmalı")]
        public void TC_004_AddItem_NegativeQuantity_ShouldThrowException()
        {
            Assert.Throws<ArgumentException>(() => _cart.AddItem(_product1, -5));
        }

        // ---------------------------------------------------------------
        // TC_005: White Box - Aynı ürün iki kez eklendiğinde miktarlar toplanmalı
        // ---------------------------------------------------------------
        [Test]
        [Description("Aynı ürün iki kez eklendiğinde sepette tek satır olmalı, miktar toplanmalı")]
        public void TC_005_AddItem_SameProductTwice_ShouldAccumulateQuantity()
        {
            _cart.AddItem(_product1, 2);
            _cart.AddItem(_product1, 3);

            Assert.That(_cart.ItemCount, Is.EqualTo(1));
            Assert.That(_cart.Items[0].Quantity, Is.EqualTo(5));
        }

        // ---------------------------------------------------------------
        // TC_006: Sepet toplamı doğru hesaplanmalı
        // Equivalence Partitioning - Geçerli ürün fiyatları
        // ---------------------------------------------------------------
        [Test]
        [Description("Birden fazla ürün eklendiğinde sepet toplamı doğru hesaplanmalı")]
        public void TC_006_GetTotal_MultipleItems_ShouldReturnCorrectSum()
        {
            _cart.AddItem(_product1, 1); // 15000
            _cart.AddItem(_product2, 2); // 500

            double expected = 15500.00;
            Assert.That(_cart.GetTotal(), Is.EqualTo(expected).Within(0.01));
        }

        // ---------------------------------------------------------------
        // TC_007: Boş sepet toplamı sıfır olmalı (Boundary)
        // ---------------------------------------------------------------
        [Test]
        [Description("Boş sepette toplam 0 TL olmalı")]
        public void TC_007_GetTotal_EmptyCart_ShouldReturnZero()
        {
            Assert.That(_cart.GetTotal(), Is.EqualTo(0.0));
        }

        // ---------------------------------------------------------------
        // TC_008: WHITE BOX - ApplyDiscount %20 indirim testi
        // BUG TESPİTİ: Metot her zaman %50 uyguluyor
        // ---------------------------------------------------------------
        [Test]
        [Description("BEKLENEN BAŞARISIZ: %20 indirim uygulandığında doğru tutar döndürülmeli - BUG #2")]
        public void TC_008_ApplyDiscount_TwentyPercent_ShouldReturnCorrectAmount()
        {
            _cart.AddItem(_product2, 4); // 4 * 250 = 1000 TL
            // %20 indirimle: 1000 * (1 - 0.20) = 800 TL bekleniyor
            // BUG: Metot 1000 * (1 - 0.5) = 500 TL döndürüyor
            double expected = 800.0;

            double result = _cart.ApplyDiscount(0.20);

            Assert.That(result, Is.EqualTo(expected).Within(0.01),
                "ApplyDiscount metodu %20 yerine %50 indirim uyguluyor - BUG #2 tespit edildi!");
        }

        // ---------------------------------------------------------------
        // TC_009: Geçersiz indirim oranı - negatif değer
        // Boundary: discountRate < 0
        // ---------------------------------------------------------------
        [Test]
        [Description("Negatif indirim oranı girildiğinde exception fırlatılmalı")]
        public void TC_009_ApplyDiscount_NegativeRate_ShouldThrowException()
        {
            _cart.AddItem(_product1, 1);

            Assert.Throws<ArgumentException>(() => _cart.ApplyDiscount(-0.1));
        }

        // ---------------------------------------------------------------
        // TC_010: Geçersiz indirim oranı - 1'den büyük
        // Boundary: discountRate > 1
        // ---------------------------------------------------------------
        [Test]
        [Description("1'den büyük indirim oranı girildiğinde exception fırlatılmalı")]
        public void TC_010_ApplyDiscount_RateGreaterThanOne_ShouldThrowException()
        {
            _cart.AddItem(_product1, 1);

            Assert.Throws<ArgumentException>(() => _cart.ApplyDiscount(1.5));
        }

        // ---------------------------------------------------------------
        // TC_011: Ürün silme işlemi doğru çalışmalı
        // ---------------------------------------------------------------
        [Test]
        [Description("Sepetten ürün silindiğinde sepet boşalmalı")]
        public void TC_011_RemoveItem_ExistingProduct_ShouldRemoveFromCart()
        {
            _cart.AddItem(_product1, 1);
            _cart.RemoveItem(_product1.Id);

            Assert.That(_cart.IsEmpty(), Is.True);
        }

        // ---------------------------------------------------------------
        // TC_012: Null ürün eklenmeye çalışılırsa exception fırlatılmalı
        // ---------------------------------------------------------------
        [Test]
        [Description("Null ürün eklenmeye çalışıldığında ArgumentNullException fırlatılmalı")]
        public void TC_012_AddItem_NullProduct_ShouldThrowArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => _cart.AddItem(null!, 1));
        }
    }
}
