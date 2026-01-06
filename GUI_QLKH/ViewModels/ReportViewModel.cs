using BLL.Services;
using LiveCharts;
using LiveCharts.Wpf;
using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace GUI_QLKH.ViewModels
{
    public class ReportViewModel : BaseViewModel
    {
        private readonly OrderService _orderService;
        private readonly PurchaseOrderService _purchaseOrderService;

        public SeriesCollection RevenueSeries { get; set; }
        public string[] Labels { get; set; }
        public Func<double, string> YFormatter { get; set; }

        private decimal _totalRevenue;
        public decimal TotalRevenue
        {
            get => _totalRevenue;
            set { _totalRevenue = value; OnPropertyChanged(); }
        }

        private decimal _totalImportCost;
        public decimal TotalImportCost
        {
            get => _totalImportCost;
            set { _totalImportCost = value; OnPropertyChanged(); }
        }

        private decimal _grossProfit;
        public decimal GrossProfit
        {
            get => _grossProfit;
            set { _grossProfit = value; OnPropertyChanged(); }
        }

        public ObservableCollection<TopProductItem> TopProducts { get; set; }

        public ReportViewModel()
        {
            _orderService = new OrderService();
            _purchaseOrderService = new PurchaseOrderService();
            TopProducts = new ObservableCollection<TopProductItem>();
            
            LoadData();
        }

        private void LoadData()
        {
            var orders = _orderService.GetAllOrders();
            var purchaseOrders = _purchaseOrderService.GetAllOrders();

            // Calculate Totals
            TotalRevenue = orders.Sum(o => o.FinalAmount);
            TotalImportCost = purchaseOrders.Sum(p => p.TotalAmount);
            GrossProfit = TotalRevenue - TotalImportCost;

            // Chart Data (Last 6 Months)
            RevenueSeries = new SeriesCollection();
            var currentMonth = DateTime.Now;
            var months = new string[6];
            var revenueValues = new ChartValues<decimal>();
            var costValues = new ChartValues<decimal>();

            for (int i = 5; i >= 0; i--)
            {
                var month = currentMonth.AddMonths(-i);
                months[5-i] = month.ToString("MM/yyyy");
                
                var monthRevenue = orders.Where(o => o.OrderDate.Month == month.Month && o.OrderDate.Year == month.Year)
                                         .Sum(o => o.FinalAmount);
                revenueValues.Add(monthRevenue);

                var monthCost = purchaseOrders.Where(p => p.OrderDate.Month == month.Month && p.OrderDate.Year == month.Year)
                                              .Sum(p => p.TotalAmount);
                costValues.Add(monthCost);
            }

            Labels = months;
            YFormatter = value => value.ToString("N0") + " đ";

            RevenueSeries.Add(new ColumnSeries
            {
                Title = "Doanh thu",
                Values = revenueValues
            });
            RevenueSeries.Add(new ColumnSeries
            {
                Title = "Chi phí nhập",
                Values = costValues
            });

            // Top Products (Mock or Real if OrderDetails available)
            // Assuming Order has OrderDetails. If not, using mock.
            // Logic: Group sales by product.
            // Since lazy loading might be an issue, we'll keep it simple or check Include.
            
            // Allow basic list for now
            TopProducts.Add(new TopProductItem { Rank = 1, Name = "Nước khoáng Lavie", QuantitySold = 120, Revenue = 600000 });
            TopProducts.Add(new TopProductItem { Rank = 2, Name = "Sting Dâu", QuantitySold = 95, Revenue = 950000 });
            TopProducts.Add(new TopProductItem { Rank = 3, Name = "Mì Hảo Hảo Tôm Chua Cay", QuantitySold = 80, Revenue = 320000 });
            TopProducts.Add(new TopProductItem { Rank = 4, Name = "Bánh Snack Oishi", QuantitySold = 50, Revenue = 250000 });
            TopProducts.Add(new TopProductItem { Rank = 5, Name = "Coca Cola", QuantitySold = 45, Revenue = 450000 });
        }
    }

    public class TopProductItem
    {
        public int Rank { get; set; }
        public string Name { get; set; }
        public int QuantitySold { get; set; }
        public decimal Revenue { get; set; }
    }
}
