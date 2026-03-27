# AkademiQ Foodera — Dinamik Yemek Sitesi (.NET 8 MVC + MongoDB)

**M&Y Yazılım Eğitim Akademi Danışmanlık** — Case Study: *Foodera*  
Foodera HTML şablonu, **ASP.NET Core MVC (.NET 8)** ve **MongoDB** ile dinamik yemek sitesine dönüştürülmüştür. UI **ViewComponent** ile modülerdir; veri **DTO** katmanı üzerinden taşınır; **Admin paneli** ile tüm içerikler için CRUD sağlanır.

**GitHub:** [https://github.com/koyapimm/AkademiQ_Foodera](https://github.com/koyapimm/AkademiQ_Foodera)

---

## Case kapsamı (özet)

| Alan | Gereksinim |
|------|------------|
| Framework | .NET 6+ (projede .NET 8) |
| Mimari | ASP.NET Core MVC |
| Veritabanı | MongoDB |
| Veri erişimi | **MongoDB C# Driver** (case metninde geçen ORM ifadesi akademik şablondan; bu projede Entity Framework kullanılmamıştır) |
| UI | ViewComponent tabanlı modüller |
| Admin | Tüm entity’ler için CRUD + dashboard (grafik + listeleme) |

**Entity’ler:** Feature, AboutSection1, AboutSection2, AboutList, StoryVideo, Product, Testimonial, SSS, SocialMedia, Order, Subscribe — her biri için Create / Read / Update / Delete.

**ViewComponent’ler:** `_DefaultHead`, `_DefaultNavbar`, `_DefaultFeature`, `_DefaultStatistic`, `_DefaultAboutSection1`, `_DefaultAboutSection2`, `_DefaultStoryVideo`, `_DefaultProduct`, `_DefaultTestimonial`, `_DefaultSSS`, `_DefaultFooter`, `_DefaultScript`.

**Case’e özel UI notları:** Navbar ve istatistikler Türkçe; AboutSection1’de “Learn More” kaldırıldı; AboutSection2 liste düzenine uyarlandı; StoryVideo’da video bağlantısı tanıtım videosu/modal ile açılır; ana sayfada **3 ürün**, referanslarda **son 5 yorum**, SSS’de **en fazla 4 soru**; abonelik ve sipariş formları MongoDB’ye kaydedilir.

---

## Kullanılan teknolojiler

- .NET 8, ASP.NET Core MVC  
- MongoDB + MongoDB.Driver  
- AutoMapper  
- Bootstrap (şablon), Chart.js (admin dashboard)  

---

## Ekran görüntüleri

Görseller `wwwroot/www/images/` altındadır; README’de doğrudan repo içi yollar kullanılmıştır.

| Ana sayfa (hero) | İstatistik & hakkımızda |
|:---:|:---:|
| ![Ana sayfa](wwwroot/www/images/foodera_hero.png) | ![İstatistik ve about](wwwroot/www/images/foodera_stat_about.png) |

| Ürünler | Referanslar |
|:---:|:---:|
| ![Ürünler](wwwroot/www/images/foodera_products.png) | ![Referanslar](wwwroot/www/images/foodera_testimonial.png) |

| Admin dashboard | Admin ürünler |
|:---:|:---:|
| ![Dashboard](wwwroot/www/images/foodera_admin_dashboard.png) | ![Ürün yönetimi](wwwroot/www/images/foodera_admin_products.png) |

| Admin siparişler | Admin aboneler |
|:---:|:---:|
| ![Siparişler](wwwroot/www/images/foodera_admin_orders.png) | ![Aboneler](wwwroot/www/images/foodera_admin_subs.png) |

---

## Kurulum

1. [MongoDB](https://www.mongodb.com/) sunucunuzu çalıştırın.  
2. `appsettings.json` içinde `DatabaseSettingsKey` altındaki **ConnectionString** ve **DatabaseName** değerlerini kendi ortamınıza göre düzenleyin.  
3. Proje kökünde:

```bash
dotnet restore
dotnet run
```

4. Tarayıcıda uygulama adresi (ör. `http://localhost:5216` — `launchSettings.json` veya konsol çıktısına bakın).

**Önemli rotalar**

- Ana sayfa: `Default/Index`  
- Admin: `Admin/Index`  
- CRUD: `Feature`, `AboutSection1`, `AboutSection2`, `AboutList`, `StoryVideo`, `Product`, `Testimonial`, `SSS`, `SocialMedia`, `Subscribe`, `Order`  
- Ana sayfa sipariş: `POST /Order/OrderNow`  
- Ana sayfa abonelik: `POST /Subscribe/SubscribeNow`  

İlk veri için (isteğe bağlı): `Seed` endpoint’i veya admin üzerinden kayıt ekleyebilirsiniz (`SeedController` / `Program.cs` içi seed mantığına bakın).

---

## LinkedIn paylaşımı (kopyala-yapıştır)

Foodera case’ini **.NET 8 MVC** ve **MongoDB** ile tamamladım. Arayüz **ViewComponent** ile modüler; veri **DTO** + **AutoMapper** ile yönetiliyor. Admin panelinde tüm içerikler için **CRUD**, dashboard’da **grafik** ve özet listeler var. Ana sayfada sipariş ve abonelik akışları veritabanına kaydediliyor.

**Repository (public):** https://github.com/koyapimm/AkademiQ_Foodera  

Görseller: ana sayfa, ürünler, referanslar, admin dashboard ve CRUD ekranları.

Etiketler: **AkademiQ** · **Eğitmen (Münire Çelikbilek)** · **Murat Hoca**

*Made in Münire Çelikbilek*

---

## Lisans / not

Bu proje eğitim amaçlı bir case çalışmasıdır. Foodera şablonu case kapsamında kullanılmıştır.
