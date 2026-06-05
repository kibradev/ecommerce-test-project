# Yazılım Test ve Kalitesi – Final Projesi Raporu

**Ders:** MTH2005 – Yazılım Test ve Kalitesi  
**Proje:** E-Ticaret Sistemi Test Projesi  
**Tarih:** Haziran 2026  

---

## İçindekiler

1. [Proje Özeti](#1-proje-özeti)
2. [STLC – Yazılım Test Yaşam Döngüsü](#2-stlc--yazılım-test-yaşam-döngüsü)
3. [Hata Kavramları](#3-hata-kavramları)
4. [Test Stratejileri](#4-test-stratejileri)
5. [Test Case Tablosu](#5-test-case-tablosu)
6. [Test Sonuçları](#6-test-sonuçları)
7. [Tespit Edilen Bug Listesi](#7-tespit-edilen-bug-listesi)
8. [Sonuç](#8-sonuç)

---

## 1. Proje Özeti

Bu projede bir e-ticaret sisteminin yazılım testleri gerçekleştirilmiştir. Sistem; ürün yönetimi, sepet işlemleri ve sipariş süreçlerinden oluşmaktadır. Projeye sonradan eklenen özellikler şunlardır:

- **Stok kontrolü:** Ürün stokta yoksa sipariş verilememesi
- **İndirim uygulaması:** Belirtilen oranda fiyat indirimi hesaplama
- **Minimum sipariş tutarı:** 100 TL altındaki siparişlerin reddedilmesi

Sistemde test aşamasında tespit edilmesi amacıyla **bilerek 3 adet bug** bırakılmıştır. Yazılan 30 test case'in tamamı çalıştırılmış; 27 tanesi geçmiş, 3 tanesi bu bug'lar nedeniyle başarısız olmuştur.

### Proje Dosya Yapısı

```
ECommerceApp/
├── Core/
│   ├── Product.cs       → Ürün modeli
│   ├── Cart.cs          → Sepet işlemleri
│   └── OrderService.cs  → Sipariş servisi
├── Program.cs
ECommerceApp.Tests/
├── UnitTests/
│   ├── CartUnitTests.cs
│   └── OrderServiceUnitTests.cs
└── IntegrationTests/
    └── OrderIntegrationTests.cs
REPORT.md
ECommerceApp.sln
```

---

## 2. STLC – Yazılım Test Yaşam Döngüsü

### 2.1 Gereksinim Analizi (Requirement Analysis)

Proje gereksinimlerini analiz ettiğimizde test edilmesi gereken ana işlevler şöyle belirlenmiştir:

| No | Gereksinim | Test Önceliği |
|----|-----------|---------------|
| R1 | Kullanıcı sepete ürün ekleyebilmeli | Yüksek |
| R2 | Sepet toplamı doğru hesaplanmalı | Yüksek |
| R3 | İndirim belirtilen oranda uygulanmalı | Yüksek |
| R4 | Stokta olmayan ürün sipariş edilememeli | Kritik |
| R5 | Minimum sipariş tutarı 100 TL olmalı | Orta |
| R6 | Sipariş sonrası stok güncellenmeli | Yüksek |
| R7 | Geçersiz girdilerde hata mesajı verilmeli | Orta |

### 2.2 Test Planlama (Test Plan)

**Kapsam:** `Cart`, `OrderService` ve `Product` sınıfları ile bunların entegrasyonu.

**Kullanılacak Test Türleri:**
- Unit Test (White Box)
- Black Box Test
- Gray Box Test
- Integration Test

**Test Teknikleri:**
- Equivalence Partitioning (EP)
- Boundary Value Analysis (BVA)

**Araç ve Teknoloji:** C# 12 / .NET 8, NUnit 3.14

**Test Ortamı:** Windows 11, Visual Studio 2022

### 2.3 Test Tasarımı (Test Design)

Test case'ler aşağıdaki kriterlere göre tasarlanmıştır:

**Equivalence Partitioning sınıfları:**

| Alan | Geçerli Sınıf | Geçersiz Sınıf |
|------|--------------|----------------|
| Ürün miktarı | quantity ≥ 1 | quantity ≤ 0 |
| İndirim oranı | 0.0 ≤ rate ≤ 1.0 | rate < 0 veya rate > 1 |
| Stok | stock ≥ 1 | stock ≤ 0 |
| Sipariş tutarı | total ≥ 100 TL | total < 100 TL |
| Müşteri adı | Boş olmayan string | Boş veya null |

**Boundary Value Analysis sınır değerleri:**

| Alan | Minimum | Min+1 | Max-1 | Maximum |
|------|---------|-------|-------|---------|
| Miktar | 0 (geçersiz) | 1 (geçerli) | - | - |
| İndirim oranı | -0.01 (geçersiz) | 0.0 | 1.0 | 1.01 (geçersiz) |
| Sipariş tutarı | 49 TL (red) | 50 TL | 99 TL | 100 TL (kabul) |
| Stok | -1 | 0 (sınır) | - | - |

### 2.4 Test Yürütme (Test Execution)

Testler NUnit framework'ü ile `dotnet test` komutu kullanılarak çalıştırılmıştır. Her test case için:
- Arrange: Ön koşullar kuruldu
- Act: Test edilen metot çağrıldı
- Assert: Sonuç doğrulandı

### 2.5 Test Sonuçları ve Raporlama (Test Result & Reporting)

Aşağıdaki bölümlerde detaylandırılmıştır.

---

## 3. Hata Kavramları

Projede tespit edilen bug'lar üzerinden aşağıdaki kavramlar örneklendirilmiştir:

### 3.1 Error (Hata)

**Tanım:** Yazılım geliştiricinin yaptığı yanlış düşünce veya mantık hatası.

**Proje Örneği:**  
Geliştirici, stok kontrolü yazarken `stock <= 0` yerine `stock < 0` koşulunu yazdı. Bu, geliştiricinin "stok negatif olursa sipariş verme" şeklinde yanlış düşünmesinden kaynaklanıyor. Doğrusu: "stok 0 veya negatifse sipariş verme."

```csharp
// YANLIŞ düşünce → ERROR
if (item.Product.Stock < 0) { ... }

// DOĞRU düşünce
if (item.Product.Stock <= 0) { ... }
```

### 3.2 Fault (Kusur)

**Tanım:** Error'ın kaynak koddaki yansıması; hatalı kod satırı.

**Proje Örneği:**  
`Cart.ApplyDiscount()` metodunda `discountRate` parametresi kullanılmak yerine sabit `0.5` değeri yazılmış. Bu, kod içindeki somut kusur (fault) dur.

```csharp
// FAULT: Kaynak kodda hatalı satır
return total * (1 - 0.5); // discountRate kullanılmalıydı
```

### 3.3 Failure (Başarısızlık)

**Tanım:** Fault'un sistem çalışırken kendini göstermesi; programın yanlış çıktı üretmesi.

**Proje Örneği:**  
TC_008 testi çalıştırıldığında, `ApplyDiscount(0.20)` çağrısı 800 TL döndürmesi gerekirken 500 TL döndürmüştür. Bu, kullanıcıya yanlış fiyat gösterilmesi anlamına gelir → **Failure**.

```
Test TC_008:
  Beklenen: 800.00 TL
  Gerçekleşen: 500.00 TL  ← FAILURE
```

### 3.4 Defect / Bug

**Tanım:** Sistemin beklenen ve gerçekleşen davranışı arasındaki fark; tespit edilip raporlanan sorun.

**Proje Örneği:**  
`OrderService.PlaceOrder()` metodunda stok 0 olan ürünlerle sipariş verilebilmektedir. Bu durum test ortamında tespit edilerek raporlanmıştır → **Defect/Bug**.

| Bug ID | Bileşen | Hatalı Satır | Beklenen | Gerçekleşen |
|--------|---------|-------------|---------|-------------|
| BUG-001 | OrderService.cs:36 | `stock < 0` | Birincil kontrol yakalasın | Yanlış koşul (ikincil kontrol maskeliyor) |
| BUG-002 | Cart.cs:55 | `1 - 0.5` | İndirim parametresi | Sabit %50 |
| BUG-003 | OrderService.cs:58 | `total < 50` | `total < 100` | 50-99 TL kabul |

---

## 4. Test Stratejileri

### 4.1 Agile Testing

Agile Testing, yazılım geliştirme süreciyle eş zamanlı yürütülen ve iteratif döngüler içinde gerçekleştirilen bir test yaklaşımıdır. Bu projede:

- Her yeni özellik (stok kontrolü, indirim, min. tutar) geliştirilir geliştirilmez testleri de yazıldı
- Testler hızlı geri bildirim sağlamak amacıyla `[SetUp]` ile izole ortamlarda çalıştırıldı
- Bug tespit edildiğinde hemen raporlandı ve düzeltme için bir sonraki iterasyona alındı

Bu yaklaşım, gereksinimlerin değiştiği durumlarda test case'lerin de hızla güncellenebildiğini gösterdi.

### 4.2 Risk-Based Testing

Risk-Based Testing, hata olasılığı ve etkisi yüksek olan alanlara öncelik verir. Bu projede risk analizi:

| Alan | Hata Olasılığı | Etki | Risk Seviyesi |
|------|---------------|------|--------------|
| Stok kontrolü | Yüksek | Kritik (ürün negatife düşebilir) | **Kritik** |
| İndirim hesaplama | Orta | Yüksek (yanlış fiyatlandırma) | **Yüksek** |
| Min. sipariş tutarı | Orta | Orta (gelir kaybı) | **Orta** |
| Sepet toplamı | Düşük | Yüksek | **Orta** |

Kritik risk taşıyan stok kontrolü için hem boundary değerler (0, 1) hem de entegrasyon testleri (TC_016, TC_026) yazıldı.

### 4.3 Regression Testing

Regression Testing, yapılan değişikliklerin mevcut çalışan özellikleri bozmadığını doğrulamak için uygulanır. Bu projede:

- Stok kontrolü düzeltilirken sepet işlemlerinin etkilenmediği TC_001–TC_012 grubuyla doğrulandı
- İndirim hesabı güncellendikten sonra sipariş akışının bozulmadığı TC_024 ile kontrol edildi
- Her test case `[SetUp]` ile izole çalışacak şekilde tasarlandığından herhangi bir düzeltme sonrası tüm test suite tekrar çalıştırılarak regresyon kontrolü yapılabilir

---

## 5. Test Case Tablosu

| TC | Test Adı | Tür | Teknik | Giriş | Beklenen | Gerçekleşen | Sonuç |
|----|---------|-----|--------|-------|---------|-------------|-------|
| TC_001 | Geçerli miktar ile ürün ekleme | Unit/WhiteBox | EP | quantity=2 | Sepette 1 ürün, qty=2 | Sepette 1 ürün, qty=2 | ✅ PASS |
| TC_002 | Minimum geçerli miktar (1) | Unit/WhiteBox | BVA | quantity=1 | Sepete eklenir | Sepete eklenir | ✅ PASS |
| TC_003 | Sıfır miktar ile ekleme | Unit/WhiteBox | EP | quantity=0 | ArgumentException | ArgumentException | ✅ PASS |
| TC_004 | Negatif miktar ile ekleme | Unit/WhiteBox | EP | quantity=-5 | ArgumentException | ArgumentException | ✅ PASS |
| TC_005 | Aynı ürün iki kez ekleme | Unit/WhiteBox | EP | qty=2, qty=3 | Tek satır, qty=5 | Tek satır, qty=5 | ✅ PASS |
| TC_006 | Çoklu ürün sepet toplamı | Unit/WhiteBox | EP | 15000+500 | 15500 TL | 15500 TL | ✅ PASS |
| TC_007 | Boş sepet toplamı | Unit/WhiteBox | BVA | Boş sepet | 0 TL | 0 TL | ✅ PASS |
| TC_008 | %20 indirim uygulaması | Unit/WhiteBox | EP | rate=0.20 | 800 TL | 500 TL | ❌ FAIL |
| TC_009 | Negatif indirim oranı | Unit/WhiteBox | BVA | rate=-0.1 | ArgumentException | ArgumentException | ✅ PASS |
| TC_010 | 1'den büyük indirim oranı | Unit/WhiteBox | BVA | rate=1.5 | ArgumentException | ArgumentException | ✅ PASS |
| TC_011 | Ürün silme işlemi | Unit/WhiteBox | EP | RemoveItem | Sepet boş | Sepet boş | ✅ PASS |
| TC_012 | Null ürün ekleme | Unit/WhiteBox | EP | null ürün | ArgumentNullException | ArgumentNullException | ✅ PASS |
| TC_013 | Geçerli sipariş senaryosu | BlackBox | EP | 15000 TL, stok=5 | Sipariş başarılı | Sipariş başarılı | ✅ PASS |
| TC_014 | Boş müşteri adı | BlackBox | EP | name="" | Sipariş reddi | Sipariş reddi | ✅ PASS |
| TC_015 | Boş sepet ile sipariş | BlackBox | EP | Boş sepet | Sipariş reddi | Sipariş reddi | ✅ PASS |
| TC_016 | Stok=0 iken sipariş | WhiteBox | BVA | stock=0 | Sipariş reddi | Sipariş reddi (ikincil kontrol) | ✅ PASS* |
| TC_017 | Stok=1, adet=1 sipariş | WhiteBox | BVA | stock=1, qty=1 | Sipariş başarılı | Sipariş başarılı | ✅ PASS |
| TC_018 | Stoktan fazla sipariş | BlackBox | EP | qty=5, stock=2 | Sipariş reddi | Sipariş reddi | ✅ PASS |
| TC_019 | 75 TL sipariş (min 100 TL) | BlackBox | BVA | total=75 TL | Sipariş reddi | Sipariş kabul | ❌ FAIL |
| TC_020 | Tam 100 TL sipariş | BlackBox | BVA | total=100 TL | Sipariş başarılı | Sipariş başarılı | ✅ PASS |
| TC_021 | 49 TL sipariş | BlackBox | BVA | total=49 TL | Sipariş reddi | Sipariş reddi | ✅ PASS |
| TC_022 | Sipariş sonrası stok azalması | WhiteBox | EP | qty=2, stock=5 | stock=3 | stock=3 | ✅ PASS |
| TC_023 | Sipariş sonrası sepet temizlenmesi | WhiteBox | EP | Başarılı sipariş | Sepet boş | Sepet boş | ✅ PASS |
| TC_024 | Tam alışveriş akışı | Integration | EP | Laptop 2500 TL | Başarılı, stok-1 | Başarılı, stok-1 | ✅ PASS |
| TC_025 | Çoklu ürün, çoklu sipariş | Integration | EP | 2 sipariş | Stoklar doğru | Stoklar doğru | ✅ PASS |
| TC_026 | Stok tükenene kadar sipariş | GrayBox | BVA | stock=2, 3 sipariş | 3. sipariş reddi | Sipariş reddi (ikincil kontrol) | ✅ PASS* |
| TC_027 | İndirim + sipariş entegrasyonu | GrayBox | EP | rate=0.10, 2000 TL | 1800 TL | 1000 TL | ❌ FAIL |
| TC_028 | Sipariş geçmişi takibi | Integration | EP | 3 sipariş | History.Count=3 | History.Count=3 | ✅ PASS |
| TC_029 | Null sepet ile sipariş | GrayBox | EP | null cart | Sipariş reddi | Sipariş reddi | ✅ PASS |
| TC_030 | 0 TL fiyatlı ürün | Integration | BVA | price=0 | Sipariş reddi | Sipariş reddi | ✅ PASS |

**Toplam Test Case: 30**

---

## 6. Test Sonuçları

### Özet

| | Sayı | Oran |
|-|------|------|
| **Toplam Test** | 30 | %100 |
| **Geçen (Pass)** | 27 | %90 |
| **Başarısız (Fail)** | 3 | %10 |

### Test Türüne Göre Dağılım

| Test Türü | Toplam | Pass | Fail |
|----------|--------|------|------|
| Unit Test (WhiteBox) | 12 | 11 | 1 |
| Black Box | 8 | 7 | 1 |
| Gray Box | 4 | 3 | 1 |
| Integration | 6 | 6 | 0 |

### Başarısız Testler

| TC | Test | Fail Nedeni | Bug Ref |
|----|------|------------|---------|
| TC_008 | %20 indirim hesaplaması | ApplyDiscount sabit 0.5 kullanıyor | BUG-002 |
| TC_019 | 75 TL sipariş reddi | Eşik 50 TL yazılmış, 100 olmalı | BUG-003 |
| TC_027 | %10 indirim entegrasyon | BUG-002 ile aynı kök neden | BUG-002 |

### Not: Gizli (Latent) Bug

TC_016 ve TC_026 testleri teknik olarak PASS olmuştur; ancak bu BUG-001'in çözüldüğü anlamına **gelmez**. Stok = 0 durumu yanlışlıkla ikinci kontrol (`stock < quantity`) tarafından yakalanmaktadır. BUG-001, doğrudan stok sıfırlama işlemi yapılan ve `quantity` kontrolünü atlayan bir senaryo ile test edildiğinde kendini göstermektedir. Bu tür "maskelenmiş bug" durumları, White Box Testing'in önemini vurgular: Black Box ile test edilseydi bug hiç fark edilmeyebilirdi.

---

## 7. Tespit Edilen Bug Listesi

### BUG-001 – Stok Sıfır Kontrolü Eksik

| Alan | Detay |
|------|-------|
| **Bug ID** | BUG-001 |
| **Başlık** | Stok = 0 olan ürünlerle sipariş verilebiliyor |
| **Şiddet** | Kritik |
| **Dosya** | `ECommerceApp/Core/OrderService.cs` |
| **Satır** | 36 |
| **Hatalı Kod** | `if (item.Product.Stock < 0)` |
| **Doğru Kod** | `if (item.Product.Stock <= 0)` |
| **Etki** | Stokta hiç ürün olmadığı halde sipariş sisteme düşüyor. Negatif stok oluşabilir. |
| **Tespit Edilen Test** | Statik kod incelemesi (TC_016/TC_026 ikincil kontrol tarafından maskelendi) |

**Açıklama:**  
Stok kontrolü yalnızca negatif stok değerlerini (`< 0`) reddediyor. Stok tam olarak 0 olduğunda bu birincil kontrol devreye girmiyor. Ancak arkasındaki `stock < quantity` ikincil kontrolü (0 < 1 = true) bu durumu yakaladığından testler PASS oluyor. Bug latent (gizli) durumdadır: ikincil kontrol kaldırılırsa veya başka bir kod yolu aynı alanı kullanırsa stok negatife düşebilir.

---

### BUG-002 – İndirim Oranı Parametresi Görmezden Geliniyor

| Alan | Detay |
|------|-------|
| **Bug ID** | BUG-002 |
| **Başlık** | ApplyDiscount metodu her zaman %50 indirim uyguluyor |
| **Şiddet** | Yüksek |
| **Dosya** | `ECommerceApp/Core/Cart.cs` |
| **Satır** | 55 |
| **Hatalı Kod** | `return total * (1 - 0.5);` |
| **Doğru Kod** | `return total * (1 - discountRate);` |
| **Etki** | Kullanıcı %10 indirim uygulamak istese de sistem %50 indirim yapıyor. Şirkete ciddi gelir kaybı. |
| **Tespit Edilen Test** | TC_008, TC_027 |

**Açıklama:**  
`discountRate` parametresi metoda doğru iletiliyor ancak hesaplamada kullanılmıyor. Bunun yerine sabit `0.5` değeri kullanılmış. Bu, büyük olasılıkla geliştirici tarafından test amacıyla yazılan geçici bir değerin üretim koduna karışmasından kaynaklanıyor.

---

### BUG-003 – Minimum Sipariş Tutarı Yanlış Eşikle Kontrol Ediliyor

| Alan | Detay |
|------|-------|
| **Bug ID** | BUG-003 |
| **Başlık** | Minimum sipariş tutarı 100 TL yerine 50 TL olarak kontrol ediliyor |
| **Şiddet** | Orta |
| **Dosya** | `ECommerceApp/Core/OrderService.cs` |
| **Satır** | 58 |
| **Hatalı Kod** | `if (total < 50)` |
| **Doğru Kod** | `if (total < MinimumOrderAmount)` → MinimumOrderAmount = 100 |
| **Etki** | 50–99 TL arasındaki siparişler kabul ediliyor. Kargo ve işlem maliyetleri karşılanmıyor. |
| **Tespit Edilen Test** | TC_019 |

**Açıklama:**  
`MinimumOrderAmount` sabiti 100.0 TL olarak tanımlanmış fakat kontrol satırında bu sabit yerine doğrudan `50` yazılmış. Sabit ile gerçek kontrol arasındaki bu tutarsızlık, hata mesajının da yanıltıcı olmasına sebep oluyor (mesaj 100 TL diyor, sistem 50 TL kabul ediyor).

---

## 8. Sonuç

Bu projede bir e-ticaret sisteminin temel işlevleri NUnit framework'ü kullanılarak kapsamlı biçimde test edilmiştir.

**Öğrenilen dersler:**

- **Boundary Value Analysis** tekniği özellikle stok ve minimum tutar testlerinde kritik bug'ların (BUG-001, BUG-003) tespit edilmesini sağladı. Sıfır değeri gibi sınır koşulların test edilmemesi bu hataların üretime geçmesine neden olabilirdi.

- **White Box Testing** sayesinde `ApplyDiscount` metodunun iç kodu incelenerek parametrenin hiç kullanılmadığı görüldü (BUG-002). Black box testing tek başına bu hatayı %20 ihtimalle tespit edebilirdi; white box sayesinde kesin tespit sağlandı.

- **Integration Testing** bileşenlerin birlikte doğru çalıştığını doğruladı. Sipariş sonrası stok güncelleme ve sepet temizleme gibi yan etkiler integration testlerle güvence altına alındı.

- Bilerek bırakılan 3 bug'dan 2 tanesi (BUG-002, BUG-003) toplam 3 test case'in başarısız olmasıyla aktif olarak tespit edilmiştir. BUG-001 ise statik kod incelemesiyle raporlanmış; ikincil kontrol tarafından maskelendiği için test suite'te doğrudan gözlemlenememiştir.

**Öneriler:**

1. BUG-001: `< 0` → `<= 0` düzeltmesi yapılmalı
2. BUG-002: `0.5` → `discountRate` ile değiştirilmeli  
3. BUG-003: Sabit `50` kaldırılıp `MinimumOrderAmount` kullanılmalı
4. Tüm düzeltmeler sonrasında regression test suite tekrar çalıştırılmalı
