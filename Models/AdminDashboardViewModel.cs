using AkademiQMongoDb.Dtos.OrderDto;
using AkademiQMongoDb.Dtos.SubscribeDto;
using System.Collections.Generic;

namespace AkademiQMongoDb.Models
{
    public class AdminDashboardViewModel
    {
        public int TotalProducts { get; set; }
        public int TotalOrders { get; set; }
        public int TodayOrders { get; set; }
        public int TotalSubscribers { get; set; }
        public int PendingOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal AverageOrderAmount { get; set; }

        // Chart.js için son 7 gün label ve data
        public List<string> OrdersLast7DaysLabels { get; set; } = new List<string>();
        public List<int> OrdersLast7DaysCounts { get; set; } = new List<int>();
        public List<string> SubscribersLast7DaysLabels { get; set; } = new List<string>();
        public List<int> SubscribersLast7DaysCounts { get; set; } = new List<int>();

        public List<ResultOrderDto> LatestOrders { get; set; } = new List<ResultOrderDto>();
        public List<ResultSubscribeDto> LatestSubscribers { get; set; } = new List<ResultSubscribeDto>();
    }
}

