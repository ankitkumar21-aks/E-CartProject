
using EcommerceWebAppProject.Models;

namespace EcommerceWebAppProject.Models.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalProducts { get; set; }

        public int TotalOrders { get; set; }

        public int TotalCustomers { get; set; }

        public decimal TotalRevenue { get; set; }

        public int PendingOrders { get; set; }

        public int DeliveredOrders { get; set; }

        public List<Order> RecentOrders { get; set; }
            = new();

        public List<Product> LowStockProducts { get; set; }
            = new();
    }
}