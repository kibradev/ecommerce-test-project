# E-Commerce Testing Project

**MTH2005 – Yazılım Test ve Kalitesi | Final Projesi**

Bu proje, bir e-ticaret sisteminin C# ve NUnit kullanılarak kapsamlı biçimde test edilmesini içermektedir.

---

## Proje Hakkında

Bir e-ticaret uygulamasında kullanıcı:
- Ürün seçer ve sepete ekler
- Stok kontrolüyle sipariş verir
- İndirim uygular
- Minimum sipariş tutarı kontrolünden geçer

Sistemde **bilerek 3 adet bug** bırakılmış ve testlerle tespit edilmiştir.

---

## Proje Yapısı

```
ecommerce-testing-project/
├── ECommerceApp/
│   ├── Core/
│   │   ├── Product.cs
│   │   ├── Cart.cs
│   │   └── OrderService.cs
│   ├── Program.cs
│   └── ECommerceApp.csproj
├── ECommerceApp.Tests/
│   ├── UnitTests/
│   │   ├── CartUnitTests.cs
│   │   └── OrderServiceUnitTests.cs
│   ├── IntegrationTests/
│   │   └── OrderIntegrationTests.cs
│   └── ECommerceApp.Tests.csproj
├── ECommerceApp.sln
└── REPORT.md
```

---

## Kullanılan Teknolojiler

| Araç | Versiyon |
|------|---------|
| C# / .NET | 8.0 |
| NUnit | 3.14 |
| NUnit3TestAdapter | 4.5.0 |

---

## Testleri Çalıştırma

```bash
# Projeyi klonla
git clone https://github.com/<kullanici>/ecommerce-testing-project.git
cd ecommerce-testing-project

# Testleri çalıştır
dotnet test ECommerceApp.sln
```

---

## Test Sonuçları

| | Sayı |
|--|------|
| Toplam Test | 30 |
| ✅ Geçen | 27 |
| ❌ Başarısız | 3 |

### Başarısız Testler (Bilerek bırakılan bug'lar)

| Test | Bug | Açıklama |
|------|-----|---------|
| TC_008 | BUG-002 | `ApplyDiscount` her zaman %50 uyguluyor, parametre görmezden geliniyor |
| TC_019 | BUG-003 | Minimum sipariş eşiği 100 TL yerine 50 TL olarak kodlanmış |
| TC_027 | BUG-002 | İndirim hatası entegrasyon testinde de gözlemlendi |

---

## Test Türleri

- **Unit Test (White Box):** Cart ve OrderService iç mantığı
- **Black Box Test:** Dışarıdan girdi/çıktı doğrulaması
- **Gray Box Test:** Kısmi iç bilgiyle entegre testler
- **Integration Test:** Bileşenlerin birlikte çalışması

**Test Teknikleri:** Equivalence Partitioning · Boundary Value Analysis

---

## Detaylı Rapor

Tüm STLC süreci, hata kavramları, test case tablosu ve bug listesi için → [REPORT.md](REPORT.md)
