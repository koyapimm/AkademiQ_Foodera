using AkademiQMongoDb.Entities;
using AkademiQMongoDb.Settings;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AkademiQMongoDb.Controllers
{
    public class SeedController : Controller
    {
        private readonly IDatabaseSettings _settings;

        public SeedController(IDatabaseSettings settings)
        {
            _settings = settings;
        }

        [HttpGet]
        public async Task<IActionResult> FillDemo(bool force = false)
        {
            var client = new MongoClient(_settings.ConnectionString);
            var database = client.GetDatabase(_settings.DatabaseName);

            var featureCollection = database.GetCollection<Feature>(_settings.FeatureCollectionName);
            if (force || await featureCollection.CountDocumentsAsync(FilterDefinition<Feature>.Empty) == 0)
            {
                if (force) await featureCollection.DeleteManyAsync(FilterDefinition<Feature>.Empty);
                await featureCollection.InsertOneAsync(new Feature
                {
                    Title = "Lezzetli yemek seçimleri harika bir yatırımdır.",
                    Description = "Foodera ile her gün taze, dengeli ve doyurucu menüler keşfedin.",
                    ImageUrl = "https://images.unsplash.com/photo-1504674900247-0877df9cc836?w=1200&q=80"
                });
            }

            var about1Collection = database.GetCollection<AboutSection1>(_settings.AboutSection1CollectionName);
            if (force || await about1Collection.CountDocumentsAsync(FilterDefinition<AboutSection1>.Empty) == 0)
            {
                if (force) await about1Collection.DeleteManyAsync(FilterDefinition<AboutSection1>.Empty);
                await about1Collection.InsertOneAsync(new AboutSection1
                {
                    Title = "Gerçek yemekleri, en kaliteli malzemelerle hazırlıyoruz.",
                    Description = "Usta şeflerimizin özenle hazırladığı menülerle sağlıklı ve lezzetli bir deneyim sunuyoruz.",
                    ImageUrl = "https://images.unsplash.com/photo-1556910103-1c02745aae4d?w=900&q=80"
                });
            }

            var about2Collection = database.GetCollection<AboutSection2>(_settings.AboutSection2CollectionName);
            if (force || await about2Collection.CountDocumentsAsync(FilterDefinition<AboutSection2>.Empty) == 0)
            {
                if (force) await about2Collection.DeleteManyAsync(FilterDefinition<AboutSection2>.Empty);
                await about2Collection.InsertOneAsync(new AboutSection2
                {
                    Title = "El yapımı lezzetler, güçlü mutfak disiplini.",
                    Description = "Yüksek hijyen standartları ve taze ürünlerle her tabakta aynı kaliteyi koruyoruz.",
                    ImageUrl = "https://images.unsplash.com/photo-1556911220-bff31c812dba?w=900&q=80"
                });
            }

            var aboutListCollection = database.GetCollection<AboutList>(_settings.AboutListCollectionName);
            if (force || await aboutListCollection.CountDocumentsAsync(FilterDefinition<AboutList>.Empty) == 0)
            {
                if (force) await aboutListCollection.DeleteManyAsync(FilterDefinition<AboutList>.Empty);
                await aboutListCollection.InsertManyAsync(new List<AboutList>
                {
                    new() { Title = "Günlük taze ürün kullanımı", IconUrl = "fa fa-check" },
                    new() { Title = "Hızlı ve güvenilir servis", IconUrl = "fa fa-check" },
                    new() { Title = "Zengin menü alternatifleri", IconUrl = "fa fa-check" }
                });
            }

            var storyCollection = database.GetCollection<StoryVideo>(_settings.StoryVideoCollectionName);
            if (force || await storyCollection.CountDocumentsAsync(FilterDefinition<StoryVideo>.Empty) == 0)
            {
                if (force) await storyCollection.DeleteManyAsync(FilterDefinition<StoryVideo>.Empty);
                await storyCollection.InsertOneAsync(new StoryVideo
                {
                    Title = "Mutfaktan Masaya Lezzet Yolculuğu",
                    Description = "Lokantamızın kısa tanıtım videosunu izleyerek mutfağımızı yakından tanıyın.",
                    VideoUrl = "https://www.youtube.com/watch?v=bZx8rPd-PKQ",
                    ImageUrl = "https://images.unsplash.com/photo-1556911220-bff31c812dba?w=900&q=80"
                });
            }

            var productCollection = database.GetCollection<Product>(_settings.ProductCollectionName);
            if (force || await productCollection.CountDocumentsAsync(FilterDefinition<Product>.Empty) == 0)
            {
                if (force) await productCollection.DeleteManyAsync(FilterDefinition<Product>.Empty);
                await productCollection.InsertManyAsync(new List<Product>
                {
                    new() { ProductName = "Izgara Tavuk Bowl", Totaltime = 25, Price = 220, OldPrice = 265, ImageUrl = "https://images.unsplash.com/photo-1512621776951-a57141f2eefd?w=900&q=80" },
                    new() { ProductName = "Akdeniz Salata Menü", Totaltime = 15, Price = 180, OldPrice = 215, ImageUrl = "https://images.unsplash.com/photo-1490645935967-10de6ba17061?w=900&q=80" },
                    new() { ProductName = "Cheeseburger Menü", Totaltime = 20, Price = 240, OldPrice = 290, ImageUrl = "https://images.unsplash.com/photo-1568901346375-23c9450c58cd?w=900&q=80" },
                    new() { ProductName = "Fit Somon Tabağı", Totaltime = 30, Price = 310, OldPrice = 360, ImageUrl = "https://images.unsplash.com/photo-1467003909585-2f8a72700288?w=900&q=80" },
                    new() { ProductName = "Mantar Soslu Makarna", Totaltime = 18, Price = 195, OldPrice = 235, ImageUrl = "https://images.unsplash.com/photo-1621996346565-e3dbc646d9a9?w=900&q=80" },
                    new() { ProductName = "Köfte + Patates Menü", Totaltime = 22, Price = 255, OldPrice = 305, ImageUrl = "https://images.unsplash.com/photo-1529042410759-befb1204b468?w=900&q=80" }
                });
            }

            var testimonialCollection = database.GetCollection<Testimonial>(_settings.TestimonialCollectionName);
            if (force || await testimonialCollection.CountDocumentsAsync(FilterDefinition<Testimonial>.Empty) == 0)
            {
                if (force) await testimonialCollection.DeleteManyAsync(FilterDefinition<Testimonial>.Empty);
                await testimonialCollection.InsertManyAsync(new List<Testimonial>
                {
                    new() { NameSurname = "Ayşe Demir", Position = "Öğrenci", Description = "Porsiyonlar dolu dolu ve her siparişte aynı kalite geliyor. Kampanyaları da çok iyi.", ImageUrl = "https://randomuser.me/api/portraits/women/12.jpg" },
                    new() { NameSurname = "Mehmet Yılmaz", Position = "Makine Mühendisi", Description = "Özellikle öğle arası için hızlı teslimat mükemmel. Fiyat/performans açısından en iyi yerlerden biri.", ImageUrl = "https://randomuser.me/api/portraits/men/32.jpg" },
                    new() { NameSurname = "Selin Kaya", Position = "Diyetisyen", Description = "Kalori dengesine dikkat eden seçenekleri olması büyük artı. Salatalar gerçekten taze geliyor.", ImageUrl = "https://randomuser.me/api/portraits/women/44.jpg" },
                    new() { NameSurname = "Can Akar", Position = "Yazılım Geliştirici", Description = "Sipariş süreci çok akıcı, canlı takip gibi hissettiriyor. Ekip arkadaşlarımla sık sipariş veriyoruz.", ImageUrl = "https://randomuser.me/api/portraits/men/14.jpg" },
                    new() { NameSurname = "Elif Şahin", Position = "Öğretmen", Description = "Hijyen ve lezzet konusunda çok güven veriyor. Çocuk menüleri de oldukça başarılı.", ImageUrl = "https://randomuser.me/api/portraits/women/30.jpg" },
                    new() { NameSurname = "Burak Koç", Position = "Avukat", Description = "Akşam saatlerinde bile sıcak ve hızlı teslimat alıyorum. Paketleme kalitesi de üst düzey.", ImageUrl = "https://randomuser.me/api/portraits/men/46.jpg" }
                });
            }

            var sssCollection = database.GetCollection<SSS>(_settings.SSSCollectionName);
            if (force || await sssCollection.CountDocumentsAsync(FilterDefinition<SSS>.Empty) == 0)
            {
                if (force) await sssCollection.DeleteManyAsync(FilterDefinition<SSS>.Empty);
                await sssCollection.InsertManyAsync(new List<SSS>
                {
                    new() { Question = "Siparişim ortalama kaç dakikada gelir?", Answer = "Yoğunluk ve mesafeye bağlı olarak siparişler ortalama 30-45 dakika içinde teslim edilir.", Order = 1, IsActive = true },
                    new() { Question = "Kapıda ödeme veya online ödeme var mı?", Answer = "Evet. Kartla online ödeme, kapıda nakit ve kapıda POS seçenekleri aktif.", Order = 2, IsActive = true },
                    new() { Question = "Vejetaryen/fit menü seçenekleri mevcut mu?", Answer = "Evet, menümüzde vejetaryen, düşük kalorili ve yüksek proteinli birçok alternatif bulunur.", Order = 3, IsActive = true },
                    new() { Question = "Toplu ofis siparişleri alıyor musunuz?", Answer = "Evet. 10+ kişilik siparişlerde önceden haber verirseniz zamanında ve toplu teslimat yapıyoruz.", Order = 4, IsActive = true },
                    new() { Question = "İçeriklerde alerjen bilgisi görebilir miyim?", Answer = "Tüm ürünlerde alerjen bilgileri belirtilir. Özel durumlar için not kısmına ekleme yapabilirsiniz.", Order = 5, IsActive = true },
                    new() { Question = "Abonelikte ne tür fırsatlar geliyor?", Answer = "Abonelere haftalık indirim kuponu, yeni ürün duyuruları ve özel kampanya kodları gönderiyoruz.", Order = 6, IsActive = true }
                });
            }

            var socialCollection = database.GetCollection<SocialMedia>(_settings.SocialMediaCollectionName);
            if (force || await socialCollection.CountDocumentsAsync(FilterDefinition<SocialMedia>.Empty) == 0)
            {
                if (force) await socialCollection.DeleteManyAsync(FilterDefinition<SocialMedia>.Empty);
                await socialCollection.InsertManyAsync(new List<SocialMedia>
                {
                    new() { Name = "Facebook", Icon = "fa fa-facebook", Url = "#", IsActive = true, Order = 1 },
                    new() { Name = "Twitter", Icon = "fa fa-twitter", Url = "#", IsActive = true, Order = 2 },
                    new() { Name = "Youtube", Icon = "fa fa-youtube", Url = "#", IsActive = true, Order = 3 },
                    new() { Name = "LinkedIn", Icon = "fa fa-linkedin", Url = "#", IsActive = true, Order = 4 },
                    new() { Name = "Instagram", Icon = "fa fa-instagram", Url = "#", IsActive = true, Order = 5 }
                });
            }

            var orderCollection = database.GetCollection<Order>(_settings.OrderCollectionName);
            if (force || await orderCollection.CountDocumentsAsync(FilterDefinition<Order>.Empty) == 0)
            {
                if (force) await orderCollection.DeleteManyAsync(FilterDefinition<Order>.Empty);
                await orderCollection.InsertManyAsync(new List<Order>
                {
                    new() { CustomerName = "Ahmet Kaya", CustomerEmail = "ahmet.kaya@gmail.com", Address = "Kadikoy / Istanbul", Phone = "5551112233", ProductName = "Izgara Tavuk Bowl", Quantity = 2, UnitPrice = 220, TotalPrice = 440, OrderDate = System.DateTime.UtcNow.AddDays(-6), Status = "Completed" },
                    new() { CustomerName = "Buse Aydin", CustomerEmail = "buse.aydin@gmail.com", Address = "Besiktas / Istanbul", Phone = "5552223344", ProductName = "Akdeniz Salata Menü", Quantity = 1, UnitPrice = 180, TotalPrice = 180, OrderDate = System.DateTime.UtcNow.AddDays(-5), Status = "Approved" },
                    new() { CustomerName = "Can Demir", CustomerEmail = "can.demir@gmail.com", Address = "Atasehir / Istanbul", Phone = "5553334455", ProductName = "Cheeseburger Menü", Quantity = 3, UnitPrice = 240, TotalPrice = 720, OrderDate = System.DateTime.UtcNow.AddDays(-4), Status = "Pending" },
                    new() { CustomerName = "Deniz Yilmaz", CustomerEmail = "deniz.yilmaz@gmail.com", Address = "Kecioren / Ankara", Phone = "5554445566", ProductName = "Mantar Soslu Makarna", Quantity = 2, UnitPrice = 195, TotalPrice = 390, OrderDate = System.DateTime.UtcNow.AddDays(-3), Status = "Completed" },
                    new() { CustomerName = "Ece Korkmaz", CustomerEmail = "ece.korkmaz@gmail.com", Address = "Nilufer / Bursa", Phone = "5555556677", ProductName = "Fit Somon Tabağı", Quantity = 1, UnitPrice = 310, TotalPrice = 310, OrderDate = System.DateTime.UtcNow.AddDays(-2), Status = "Pending" },
                    new() { CustomerName = "Furkan Celik", CustomerEmail = "furkan.celik@gmail.com", Address = "Konak / Izmir", Phone = "5556667788", ProductName = "Köfte + Patates Menü", Quantity = 2, UnitPrice = 255, TotalPrice = 510, OrderDate = System.DateTime.UtcNow.AddDays(-1), Status = "Approved" },
                    new() { CustomerName = "Gizem Sahin", CustomerEmail = "gizem.sahin@gmail.com", Address = "Muratpasa / Antalya", Phone = "5557778899", ProductName = "Izgara Tavuk Bowl", Quantity = 1, UnitPrice = 220, TotalPrice = 220, OrderDate = System.DateTime.UtcNow, Status = "Pending" }
                });
            }

            var subscribeCollection = database.GetCollection<Subscribe>(_settings.SubscribeCollectionName);
            if (force || await subscribeCollection.CountDocumentsAsync(FilterDefinition<Subscribe>.Empty) == 0)
            {
                if (force) await subscribeCollection.DeleteManyAsync(FilterDefinition<Subscribe>.Empty);
                await subscribeCollection.InsertManyAsync(new List<Subscribe>
                {
                    new() { Email = "ayse.demir@mail.com", CreatedDate = System.DateTime.UtcNow.AddDays(-6) },
                    new() { Email = "mehmet.yilmaz@mail.com", CreatedDate = System.DateTime.UtcNow.AddDays(-5) },
                    new() { Email = "selin.kaya@mail.com", CreatedDate = System.DateTime.UtcNow.AddDays(-4) },
                    new() { Email = "can.akar@mail.com", CreatedDate = System.DateTime.UtcNow.AddDays(-3) },
                    new() { Email = "elif.sahin@mail.com", CreatedDate = System.DateTime.UtcNow.AddDays(-2) },
                    new() { Email = "burak.koc@mail.com", CreatedDate = System.DateTime.UtcNow.AddDays(-1) },
                    new() { Email = "gizem.sahin@mail.com", CreatedDate = System.DateTime.UtcNow }
                });
            }

            return RedirectToAction("Index", "Default");
        }
    }
}

