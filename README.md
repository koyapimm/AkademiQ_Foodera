# 🍽️ Foodera — Dinamik Yemek Sitesi

Modern, dinamik ve tamamen yönetilebilir yemek / restoran vitrin uygulaması. **ASP.NET Core MVC (.NET 8)** ve **MongoDB** ile geliştirilmiştir. UI, **Foodera** HTML şablonu üzerine **ViewComponent** mimarisiyle modülerleştirilmiştir.

**AkademiQ Case Study** · [GitHub Repository](https://github.com/koyapimm/AkademiQ_Foodera)

![Ana sayfa — Hero](wwwroot/www/images/foodera_hero.png)

---

## ✨ Özellikler

### 🌐 Frontend (Ana Site)

- **Modern şablon** — Foodera teması, Bootstrap ve özel CSS (`wwwroot/www/css/`)
- **Responsive** — Mobil ve masaüstü uyumlu düzen
- **ViewComponent mimarisi** — Tekrar kullanılabilir, bakımı kolay parçalar
- **Türkçe arayüz** — Navbar, istatistikler, formlar ve SSS Türkçe
- **SEO dostu iskelet** — Anlamlı başlıklar ve semantik bölümler

### 🍳 Ana Site Bölümleri

| Bölüm | Açıklama |
|--------|-----------|
| **Hero / Özellikler** | Dinamik özellik (Feature) alanı |
| **İstatistikler** | Türkçe, statik ve anlamlı sayılar |
| **Hakkımızda 1 & 2** | İki ayrı içerik bloğu; AboutSection1’de “Learn More” kaldırıldı (case) |
| **Hakkımızda listesi** | AboutList ile ikonlu maddeler |
| **Hikaye / Video** | Tanıtım videosu; bağlantı tıklanınca modal / embed |
| **Ürünler** | Ana sayfada **3 ürün**; “Sipariş Ver” → modal → **Order** koleksiyonuna kayıt |
| **Referanslar** | **Son 5** müşteri yorumu |
| **SSS** | Veritabanından en fazla **4** aktif soru |
| **Footer & Sosyal** | Sosyal medya linkleri admin’den |
| **Abonelik** | E-posta → **Subscribe** koleksiyonuna kayıt |

![İstatistik ve hakkımızda](wwwroot/www/images/foodera_stat_about.png)

### 📊 Ürünler & Referanslar

| Ürünler | Müşteri yorumları |
|:---:|:---:|
| ![Ürünler](wwwroot/www/images/foodera_products.png) | ![Referanslar](wwwroot/www/images/foodera_testimonial.png) |

---

## 🔐 Admin Panel

Tek bir MVC uygulaması içinde güçlü yönetim ekranları: tüm içerikler için **tam CRUD** ve özet **dashboard**.

### Dashboard

- Toplam kayıt özeti  
- **Chart.js** ile grafik (ör. son dönem sipariş eğilimi)  
- Son siparişler / hızlı liste  

![Admin Dashboard](wwwroot/www/images/foodera_admin_dashboard.png)

### Yönetim Modülleri

| Modül | Ekran görüntüsü | İşlevler |
|--------|-----------------|----------|
| **Ürünler** | ![Admin Ürünler](wwwroot/www/images/foodera_admin_products.png) | Ekle / güncelle / sil, görsel URL |
| **Siparişler** | ![Admin Siparişler](wwwroot/www/images/foodera_admin_orders.png) | Ana siteden gelen siparişleri yönetme |
| **Aboneler** | ![Admin Aboneler](wwwroot/www/images/foodera_admin_subs.png) | Newsletter kayıtları |
| **Feature, About, Story, SSS, vb.** | — | Her entity için liste + formlar |

Sol menüde modüllere linkler ve ikonlar; şablon: `wwwroot/template` (admin tema).

---

## 🛠️ Teknolojiler

| Kategori | Teknoloji |
|----------|-----------|
| **Runtime** | .NET 8 |
| **Web** | ASP.NET Core MVC |
| **Veritabanı** | MongoDB |
| **Veri erişimi** | **MongoDB C# Driver** (MongoDB.Bson / MongoDB.Driver) |
| **Eşleme** | AutoMapper |
| **DTO** | Entity başına Create / Update / Result / GetById DTO’ları |
| **UI (public)** | Foodera HTML + Bootstrap, `wwwroot/www` |
| **UI (admin)** | Admin şablonu, Chart.js |
| **Desen** | Servis katmanı + ViewComponent + generic Mongo servis altyapısı |

> **Not:** Akademik case metninde bazen “ORM / EF Core” geçebilir; bu projede ilişkisel veritabanı ve Entity Framework **kullanılmamıştır**. Veri katmanı doğrudan **MongoDB** üzerindedir.

---

## 📁 Proje Yapısı

```
AkademiQMongoDb/
├── Controllers/              # MVC + Admin CRUD + Default + Order/Subscribe POST
├── Dtos/                     # Create / Update / Result / GetById (entity klasörleri)
├── Entities/                 # MongoDB koleksiyon modelleri
├── Mapping/                  # AutoMapper profilleri
├── Services/                 # Entity bazlı servisler (interface + implementation)
├── Settings/                 # DatabaseSettings, bağlantı ve koleksiyon adları
├── ViewComponents/           # _Default* bileşenleri
├── Views/
│   ├── Default/              # Ana sayfa (ViewComponent birleşimi)
│   ├── Admin/                # Dashboard ve layout
│   ├── Shared/Components/    # ViewComponent view’ları
│   └── …                     # Her entity için CRUD view’ları
├── wwwroot/
│   ├── www/                  # Foodera statikleri (css, js, images, README görselleri)
│   └── template/             # Admin panel varlıkları
├── Program.cs                # DI, Mongo, pipeline, isteğe bağlı seed
├── appsettings.json          # ConnectionString, DatabaseName, koleksiyon isimleri
└── README.md
```

---

## 🗄️ Veri Modeli (MongoDB Koleksiyonları)

| # | Koleksiyon / Entity | Özet |
|---|---------------------|------|
| 1 | **Feature** | Başlık, açıklama, görsel |
| 2 | **AboutSection1** | Hakkımızda blok 1 |
| 3 | **AboutSection2** | Hakkımızda blok 2 |
| 4 | **AboutList** | Liste maddeleri (ikon + başlık) |
| 5 | **StoryVideo** | Video / görsel tanıtım |
| 6 | **Product** | Ürün vitrin |
| 7 | **Testimonial** | Müşteri yorumları |
| 8 | **SSS** | Sıkça sorulan sorular (sıra, aktif) |
| 9 | **SocialMedia** | Sosyal linkler |
| 10 | **Order** | Sipariş kayıtları |
| 11 | **Subscribe** | E-posta aboneleri |

Tümü için admin tarafında **Create, Read, Update, Delete** akışları tanımlıdır.

---

## 🚀 Kurulum

### Gereksinimler

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [MongoDB](https://www.mongodb.com/try/download/community) (yerel veya Atlas)
- Git
- Visual Studio 2022 / VS Code / Rider

### Adım 1 — Repoyu alın

```bash
git clone https://github.com/koyapimm/AkademiQ_Foodera.git
cd AkademiQ_Foodera
```

*(Klasör adı klonladığınız repoya göre değişebilir.)*

### Adım 2 — Bağlantıyı ayarlayın

`appsettings.json` içinde `DatabaseSettingsKey` bölümünü düzenleyin:

```json
"DatabaseSettingsKey": {
  "ConnectionString": "mongodb://localhost:27017",
  "DatabaseName": "FooderaDb"
}
```

### Adım 3 — Çalıştırın

```bash
dotnet restore
dotnet run
```

Konsolda veya `Properties/launchSettings.json` içinde görünen URL’yi tarayıcıda açın (ör. `http://localhost:5216`).

### Adım 4 — İlk veri (isteğe bağlı)

Boş koleksiyonlar için `Program.cs` veya `SeedController` ile örnek veri eklenebilir; ayrıca tüm içerik **admin panelden** yönetilebilir.

---

## 🧭 Önemli Rotalar

| Amaç | Rota / aksiyon |
|------|----------------|
| Ana sayfa | `/Default/Index` |
| Admin dashboard | `/Admin/Index` |
| CRUD modülleri | `/Feature`, `/AboutSection1`, `/Product`, `/Order`, … |
| Ana sayfa sipariş | `POST /Order/OrderNow` |
| Ana sayfa abonelik | `POST /Subscribe/SubscribeNow` |

---

## 🎨 Özelleştirme

### Renk ve tipografi

Genel site stilleri: `wwwroot/www/css/style.css`  
Admin: `wwwroot/template/...` altındaki admin CSS.

### Logo / navbar

`Views/Shared/Components/_DefaultNavbarComponentPartial/Default.cshtml` ve `wwwroot/www/images/` içeriğini güncelleyin.

---

## 📢 LinkedIn (kopyala-yapıştır)

Foodera case’ini **.NET 8 MVC** ve **MongoDB** ile tamamladım. Arayüz **ViewComponent** ile modüler; veri **DTO** ve **AutoMapper** ile yönetiliyor. Admin’de tam **CRUD**, dashboard’da **grafik** ve özet listeler var. Ana sayfada sipariş ve abonelik akışları veritabanına yazılıyor.

**Repo:** https://github.com/koyapimm/AkademiQ_Foodera  

Etiketler: **AkademiQ** · **Eğitmen (Münire Çelikbilek)** · **Murat Hoca**  
*Made in Münire Çelikbilek*

---

## 🙏 Teşekkürler

- **M&Y Yazılım Eğitim Akademi Danışmanlık** — case ve eğitim süreci için  
- **Foodera** şablonu — UI temeli için  
- **.NET & MongoDB** toplulukları  

---

⭐ Beğendiyseniz yıldız vermeyi unutmayın.

📢 Soru ve öneriler için Issue açabilirsiniz.

`#AspNetCore` `#MongoDB` `#MVC` `#ViewComponent` `#DTO` `#Foodera` `#AkademiQ` `#DotNet8`

---

## 📄 Lisans / Not

Bu proje **eğitim amaçlı** bir case çalışmasıdır. Foodera şablonu akademik proje kapsamında kullanılmıştır.
