using AkademiQMongoDb.Services.ProductServices;
using AkademiQMongoDb.Services.TestimonialServices;
using AkademiQMongoDb.Services.FeatureServices;
using AkademiQMongoDb.Services.AboutSection1Services;
using AkademiQMongoDb.Services.AboutSection2Services;
using AkademiQMongoDb.Services.StoryVideoServices;
using AkademiQMongoDb.Services.AboutListServices;
using AkademiQMongoDb.Services.SSSServices;
using AkademiQMongoDb.Services.SocialMediaServices;
using AkademiQMongoDb.Services.OrderServices;
using AkademiQMongoDb.Services.SubscribeServices;
using AkademiQMongoDb.Settings;
using AkademiQMongoDb.Entities;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ITestimonialService, TestimonialService>();
builder.Services.AddScoped<IFeatureService, FeatureService>();
builder.Services.AddScoped<IAboutSection1Service, AboutSection1Service>();
builder.Services.AddScoped<IAboutSection2Service, AboutSection2Service>();
builder.Services.AddScoped<IStoryVideoService, StoryVideoService>();
builder.Services.AddScoped<IAboutListService, AboutListService>();
builder.Services.AddScoped<ISSSService, SSSService>();
builder.Services.AddScoped<ISocialMediaService, SocialMediaService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<ISubscribeService, SubscribeService>();
builder.Services.AddAutoMapper(Assembly.GetExecutingAssembly());
builder.Services.Configure<DatabaseSettings>(builder.Configuration.GetSection("DatabaseSettingsKey"));
builder.Services.AddScoped<IDatabaseSettings>(sp =>
{
    return sp.GetRequiredService<IOptions<DatabaseSettings>>().Value;
});

var app = builder.Build();

await SeedSampleDataAsync(app.Services);

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

static async Task SeedSampleDataAsync(IServiceProvider serviceProvider)
{
    using var scope = serviceProvider.CreateScope();
    var settings = scope.ServiceProvider.GetRequiredService<IDatabaseSettings>();
    var client = new MongoClient(settings.ConnectionString);
    var database = client.GetDatabase(settings.DatabaseName);

    var featureCollection = database.GetCollection<Feature>(settings.FeatureCollectionName);
    if (await featureCollection.CountDocumentsAsync(FilterDefinition<Feature>.Empty) == 0)
    {
        await featureCollection.InsertOneAsync(new Feature
        {
            Title = "Lezzetli yemek seçimleri harika bir yatırımdır.",
            Description = "Foodera ile her gün taze, dengeli ve doyurucu menüler keşfedin.",
            ImageUrl = "https://images.unsplash.com/photo-1504674900247-0877df9cc836?w=1200&q=80"
        });
    }

    var about1Collection = database.GetCollection<AboutSection1>(settings.AboutSection1CollectionName);
    if (await about1Collection.CountDocumentsAsync(FilterDefinition<AboutSection1>.Empty) == 0)
    {
        await about1Collection.InsertOneAsync(new AboutSection1
        {
            Title = "Gerçek yemekleri, en kaliteli malzemelerle hazırlıyoruz.",
            Description = "Usta şeflerimizin özenle hazırladığı menülerle sağlıklı ve lezzetli bir deneyim sunuyoruz.",
            ImageUrl = "https://images.unsplash.com/photo-1556910103-1c02745aae4d?w=900&q=80"
        });
    }

    var about2Collection = database.GetCollection<AboutSection2>(settings.AboutSection2CollectionName);
    if (await about2Collection.CountDocumentsAsync(FilterDefinition<AboutSection2>.Empty) == 0)
    {
        await about2Collection.InsertOneAsync(new AboutSection2
        {
            Title = "El yapımı lezzetler, güçlü mutfak disiplini.",
            Description = "Yüksek hijyen standartları ve taze ürünlerle her tabakta aynı kaliteyi koruyoruz.",
            ImageUrl = "https://images.unsplash.com/photo-1556911220-bff31c812dba?w=900&q=80"
        });
    }

    var aboutListCollection = database.GetCollection<AboutList>(settings.AboutListCollectionName);
    if (await aboutListCollection.CountDocumentsAsync(FilterDefinition<AboutList>.Empty) == 0)
    {
        await aboutListCollection.InsertManyAsync(new List<AboutList>
        {
            new() { Title = "Günlük taze ürün kullanımı", IconUrl = "fa fa-check" },
            new() { Title = "Hızlı ve güvenilir servis", IconUrl = "fa fa-check" },
            new() { Title = "Zengin menü alternatifleri", IconUrl = "fa fa-check" }
        });
    }

    var storyCollection = database.GetCollection<StoryVideo>(settings.StoryVideoCollectionName);
    if (await storyCollection.CountDocumentsAsync(FilterDefinition<StoryVideo>.Empty) == 0)
    {
        await storyCollection.InsertOneAsync(new StoryVideo
        {
            Title = "Mutfaktan Masaya Lezzet Yolculuğu",
            Description = "Lokantamızın kısa tanıtım videosunu izleyerek mutfağımızı yakından tanıyın.",
            VideoUrl = "https://www.youtube.com/watch?v=bZx8rPd-PKQ",
            ImageUrl = "https://images.unsplash.com/photo-1556911220-bff31c812dba?w=900&q=80"
        });
    }

    var productCollection = database.GetCollection<Product>(settings.ProductCollectionName);
    if (await productCollection.CountDocumentsAsync(FilterDefinition<Product>.Empty) == 0)
    {
        await productCollection.InsertManyAsync(new List<Product>
        {
            new() { ProductName = "Izgara Tavuk Bowl", Totaltime = 25, Price = 220, OldPrice = 260, ImageUrl = "https://images.unsplash.com/photo-1512621776951-a57141f2eefd?w=900&q=80" },
            new() { ProductName = "Akdeniz Salata Menü", Totaltime = 15, Price = 180, OldPrice = 210, ImageUrl = "https://images.unsplash.com/photo-1490645935967-10de6ba17061?w=900&q=80" },
            new() { ProductName = "Cheeseburger Menü", Totaltime = 20, Price = 240, OldPrice = 280, ImageUrl = "https://images.unsplash.com/photo-1568901346375-23c9450c58cd?w=900&q=80" }
        });
    }

    var testimonialCollection = database.GetCollection<Testimonial>(settings.TestimonialCollectionName);
    if (await testimonialCollection.CountDocumentsAsync(FilterDefinition<Testimonial>.Empty) == 0)
    {
        await testimonialCollection.InsertManyAsync(new List<Testimonial>
        {
            new() { NameSurname = "Ayşe Demir", Position = "Öğrenci", Description = "Porsiyonlar doyurucu, servis çok hızlı.", ImageUrl = "https://randomuser.me/api/portraits/women/12.jpg" },
            new() { NameSurname = "Mehmet Yılmaz", Position = "Mühendis", Description = "Fiyat performans açısından çok başarılı.", ImageUrl = "https://randomuser.me/api/portraits/men/32.jpg" },
            new() { NameSurname = "Selin Kaya", Position = "Diyetisyen", Description = "Sağlıklı seçeneklerin artmış olması harika.", ImageUrl = "https://randomuser.me/api/portraits/women/44.jpg" },
            new() { NameSurname = "Can Akar", Position = "Yazılım Geliştirici", Description = "Online sipariş süreci çok pratik.", ImageUrl = "https://randomuser.me/api/portraits/men/14.jpg" },
            new() { NameSurname = "Elif Şahin", Position = "Öğretmen", Description = "Lezzet ve hijyen konusunda çok memnun kaldık.", ImageUrl = "https://randomuser.me/api/portraits/women/30.jpg" }
        });
    }

    var sssCollection = database.GetCollection<SSS>(settings.SSSCollectionName);
    if (await sssCollection.CountDocumentsAsync(FilterDefinition<SSS>.Empty) == 0)
    {
        await sssCollection.InsertManyAsync(new List<SSS>
        {
            new() { Question = "Sipariş ne kadar sürede gelir?", Answer = "Yoğunluğa bağlı olarak 30-45 dakika içinde teslim edilir.", Order = 1, IsActive = true },
            new() { Question = "Online ödeme alıyor musunuz?", Answer = "Evet, kredi kartı ve banka kartı ile ödeme yapabilirsiniz.", Order = 2, IsActive = true },
            new() { Question = "Vejetaryen menü var mı?", Answer = "Evet, menümüzde çeşitli vejetaryen alternatifler bulunuyor.", Order = 3, IsActive = true },
            new() { Question = "Toplu sipariş verebilir miyim?", Answer = "Evet, toplu siparişler için önceden bizimle iletişime geçebilirsiniz.", Order = 4, IsActive = true }
        });
    }

    var socialCollection = database.GetCollection<SocialMedia>(settings.SocialMediaCollectionName);
    if (await socialCollection.CountDocumentsAsync(FilterDefinition<SocialMedia>.Empty) == 0)
    {
        await socialCollection.InsertManyAsync(new List<SocialMedia>
        {
            new() { Name = "Facebook", Icon = "fa fa-facebook", Url = "#", IsActive = true, Order = 1 },
            new() { Name = "Twitter", Icon = "fa fa-twitter", Url = "#", IsActive = true, Order = 2 },
            new() { Name = "Youtube", Icon = "fa fa-youtube", Url = "#", IsActive = true, Order = 3 },
            new() { Name = "LinkedIn", Icon = "fa fa-linkedin", Url = "#", IsActive = true, Order = 4 },
            new() { Name = "Instagram", Icon = "fa fa-instagram", Url = "#", IsActive = true, Order = 5 }
        });
    }
}
