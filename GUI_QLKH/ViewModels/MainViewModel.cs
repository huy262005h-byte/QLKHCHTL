using BLL.Services;
using DAL.Entities;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using System.IO;
using System.Text;
using System.Diagnostics;
using System.Windows;

namespace GUI_QLKH.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private readonly OrderService _orderService;
        private readonly CustomerService _customerService;
        private readonly ProductService _productService;
        private readonly CategoryService _categoryService;

        private int _totalCustomers;
        private decimal _todayRevenue;
        private int _lowStockAlerts;
        private int _onlineEmployees = 5; // Static for demo

        public int TotalCustomers
        {
            get => _totalCustomers;
            set { _totalCustomers = value; OnPropertyChanged(); }
        }
        
        public decimal TodayRevenue
        {
            get => _todayRevenue;
            set { _todayRevenue = value; OnPropertyChanged(); }
        }

        public int LowStockAlerts
        {
            get => _lowStockAlerts;
            set { _lowStockAlerts = value; OnPropertyChanged(); }
        }

        public int OnlineEmployees
        {
            get => _onlineEmployees;
            set { _onlineEmployees = value; OnPropertyChanged(); }
        }

        public ObservableCollection<Order> RecentOrders { get; set; }

        public System.Windows.Input.ICommand OpenPOSCommand { get; set; }
        public System.Windows.Input.ICommand AddCustomerCommand { get; set; }
        public System.Windows.Input.ICommand AddProductCommand { get; set; }
        public System.Windows.Input.ICommand LogoutCommand { get; set; }
        public System.Windows.Input.ICommand NavigateCommand { get; set; }
        public System.Windows.Input.ICommand AddEmployeeCommand { get; set; }
        public System.Windows.Input.ICommand ExportReportCommand { get; set; }

        private object _currentView;
        public object CurrentView
        {
            get => _currentView;
            set { _currentView = value; OnPropertyChanged(); }
        }

        public MainViewModel()
        {
            _orderService = new OrderService();
            _customerService = new CustomerService();
            _productService = new ProductService();
            _categoryService = new CategoryService();
            
            RecentOrders = new ObservableCollection<Order>();
            
            NavigateCommand = new RelayCommand(p => ExecuteNavigation(p?.ToString()));
            
            OpenPOSCommand = new RelayCommand(o => {
                var posWindow = new Views.EmployeePOSWindow();
                posWindow.Show();
            });

            AddCustomerCommand = new RelayCommand(o => {
                var win = new Views.AddCustomerWindow();
                if (win.ShowDialog() == true)
                {
                    _customerService.AddOrUpdateCustomer(win.NewCustomer);
                    LoadDashboardData(); // Refresh data
                }
            });

            AddProductCommand = new RelayCommand(o => {
                var categories = _categoryService.GetAllCategories();
                var win = new Views.AddProductWindow(categories);
                if (win.ShowDialog() == true)
                {
                    _productService.AddProduct(win.NewProduct);
                    LoadDashboardData();
                }
            });

            AddEmployeeCommand = new RelayCommand(o => {
                var win = new Views.AddEmployeeWindow();
                if (win.ShowDialog() == true)
                {
                    // Assuming EmployeeService is accessible or instantiated here, 
                    // or just show it. Ideally MainViewModel should have an EmployeeService or delegate,
                    // but for Quick Action on Dashboard, we might just let the Window handle itself if it had logic,
                    // BUT AddEmployeeWindow usually returns data. 
                    // Let's instantiate EmployeeService locally if needed or just rely on the fact we need to refresh.
                    var empService = new EmployeeService();
                    empService.AddEmployee(win.NewUser, win.Password);
                    LoadDashboardData();
                }
            });

            ExportReportCommand = new RelayCommand(ExecuteExportReport);

            LogoutCommand = new RelayCommand(o => {
                App.CurrentUser = null;
                var loginWindow = new Views.LoginWindow();
                loginWindow.Show();
                if (o is System.Windows.Window win) win.Close();
            });

            LoadDashboardData();
            ExecuteNavigation("Trang chủ");
        }

        private void ExecuteNavigation(string destination)
        {
            switch (destination)
            {
                case "Trang chủ":
                    CurrentView = new Views.UserControls.DashboardView();
                    break;
                case "Đơn bán hàng":
                    CurrentView = new Views.UserControls.SalesOrderListView();
                    break;
                case "Khách hàng":
                    CurrentView = new Views.UserControls.CustomerListView();
                    break;
                case "Hàng hóa":
                    CurrentView = new Views.UserControls.ProductListView();
                    break;
                case "Danh mục hàng":
                    CurrentView = new Views.UserControls.CategoryListView();
                    break;
                case "Đơn nhập hàng":
                    CurrentView = new Views.UserControls.PurchaseOrderListView();
                    break;
                case "Tình trạng kho":
                    CurrentView = new Views.UserControls.InventoryStatusView();
                    break;
                case "Khuyến mãi":
                    CurrentView = new Views.UserControls.PromotionListView();
                    break;
                case "Dòng tiền":
                    CurrentView = new Views.UserControls.CashflowView();
                    break;
                case "Báo cáo & Thống kê":
                    CurrentView = new Views.UserControls.ReportView();
                    break;
                case "Nhân viên":
                    CurrentView = new Views.UserControls.EmployeeListView();
                    break;
                case "Nhóm khách hàng":
                    CurrentView = new Views.UserControls.CustomerGroupView();
                    break;
                case "Cài đặt":
                    CurrentView = new Views.UserControls.SettingsView();
                    break;
                case "Điểm tích lũy":
                    CurrentView = new Views.UserControls.LoyaltyConfigView();
                    break;
                default:
                    // Show placeholder for unimplemented views
                    System.Windows.MessageBox.Show($"Chức năng '{destination}' đang được phát triển.", "Thông báo");
                    break;
            }
        }

        private void LoadDashboardData()
        {
            RecentOrders.Clear();
            
            var customers = _customerService.GetAllCustomers();
            TotalCustomers = customers.Count;

            var allOrders = _orderService.GetAllOrders();
            var today = System.DateTime.Today;
            TodayRevenue = allOrders.Where(o => o.OrderDate.Date == today).Sum(o => o.FinalAmount);

            var recent = _orderService.GetRecentOrders(5);
            foreach (var order in recent)
            {
                RecentOrders.Add(order);
            }

            var products = _productService.GetAllProducts();
            LowStockAlerts = products.Count(p => p.StockQuantity < 10);
            
            // If it's truly a fresh DB, these might be 0. 
            // The seeding in AuthService will provide some data.
        }
        private void ExecuteExportReport(object obj)
        {
            try 
            {
                string filePath = Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.Desktop), $"BaoCaoTongQuan_{System.DateTime.Now:ddMMyyyy_HHmmss}.csv");
                
                var sb = new StringBuilder();
                sb.AppendLine("BÁO CÁO TỔNG QUAN HỆ THỐNG");
                sb.AppendLine($"Ngày xuất,{System.DateTime.Now:dd/MM/yyyy HH:mm:ss}");
                sb.AppendLine();
                sb.AppendLine($"Tổng khách hàng,{TotalCustomers}");
                sb.AppendLine($"Doanh thu hôm nay,{TodayRevenue}");
                sb.AppendLine($"Cảnh báo tồn kho,{LowStockAlerts}");
                sb.AppendLine($"Nhân viên Online,{OnlineEmployees}");
                sb.AppendLine();
                sb.AppendLine("GIAO DỊCH GẦN NHẤT");
                sb.AppendLine("Mã đơn,Ngày,Khách hàng,Thành tiền");
                
                foreach(var order in RecentOrders)
                {
                    string custName = order.Customer != null ? order.Customer.FullName : "Khách lẻ";
                    sb.AppendLine($"{order.Id},{order.OrderDate:dd/MM/yyyy HH:mm},\"{custName}\",{order.FinalAmount}");
                }

                File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
                
                if (MessageBox.Show($"Đã xuất báo cáo thành công tại: {filePath}\nBạn có muốn mở file không?", "Xuất Báo Cáo", MessageBoxButton.YesNo, MessageBoxImage.Information) == MessageBoxResult.Yes)
                {
                    Process.Start(filePath);
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất báo cáo: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
