using AkademiQMongoDb.Dtos.OrderDto;
using AkademiQMongoDb.Models;
using AkademiQMongoDb.Services.OrderServices;
using AkademiQMongoDb.Services.ProductServices;
using AkademiQMongoDb.Services.SubscribeServices;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;

namespace AkademiQMongoDb.Controllers
{
    public class AdminController : Controller
    {
        private readonly IProductService _productService;
        private readonly IOrderService _orderService;
        private readonly ISubscribeService _subscribeService;

        public AdminController(IProductService productService, IOrderService orderService, ISubscribeService subscribeService)
        {
            _productService = productService;
            _orderService = orderService;
            _subscribeService = subscribeService;
        }

        // Admin layout can be used as a simple entrypoint if needed.
        public IActionResult _AdminLayout()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var products = await _productService.GetAllProductAsync();
            var orders = await _orderService.GetAllAsync();
            var subscribers = await _subscribeService.GetAllAsync();

            var now = DateTime.UtcNow.Date;
            var last7 = Enumerable.Range(0, 7)
                .Select(i => now.AddDays(-6 + i))
                .ToList();

            var labels = last7.Select(d => d.ToString("dd.MM")).ToList();
            var counts = last7.Select(d => orders.Count(o => o.OrderDate.Date == d)).ToList();
            var subscriberCounts = last7.Select(d => subscribers.Count(s => s.CreatedDate.Date == d)).ToList();

            var todayOrders = orders.Count(o => o.OrderDate.Date == now);
            var pendingOrders = orders.Count(o => string.Equals(o.Status, "Pending", StringComparison.OrdinalIgnoreCase));
            var totalRevenue = orders.Sum(o => o.TotalPrice);
            var averageOrderAmount = orders.Count == 0 ? 0 : orders.Average(o => o.TotalPrice);

            var vm = new AdminDashboardViewModel
            {
                TotalProducts = products.Count,
                TotalOrders = orders.Count,
                TodayOrders = todayOrders,
                TotalSubscribers = subscribers.Count,
                PendingOrders = pendingOrders,
                TotalRevenue = totalRevenue,
                AverageOrderAmount = Math.Round(averageOrderAmount, 2),
                OrdersLast7DaysLabels = labels,
                OrdersLast7DaysCounts = counts,
                SubscribersLast7DaysLabels = labels,
                SubscribersLast7DaysCounts = subscriberCounts,
                LatestOrders = orders
                    .OrderByDescending(o => o.OrderDate)
                    .Take(5)
                    .ToList(),
                LatestSubscribers = subscribers
                    .OrderByDescending(s => s.CreatedDate)
                    .Take(5)
                    .ToList()
            };

            return View(vm);
        }
    }
}
