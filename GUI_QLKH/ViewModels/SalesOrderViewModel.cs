using BLL.Services;
using DAL.Entities;
using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Linq;
using System.IO;
using System.Text;
using System.Diagnostics;
using System.Windows;

namespace GUI_QLKH.ViewModels
{
    public class SalesOrderViewModel : BaseViewModel
    {
        private readonly OrderService _orderService;

        public ObservableCollection<Order> Orders { get; set; }

        private Order _selectedOrder;
        public Order SelectedOrder
        {
            get => _selectedOrder;
            set { _selectedOrder = value; OnPropertyChanged(); }
        }

        public ICommand PrintReportCommand { get; set; }

        public SalesOrderViewModel()
        {
            _orderService = new OrderService();
            Orders = new ObservableCollection<Order>();

            PrintReportCommand = new RelayCommand(ExecutePrintReport);

            LoadOrders();
        }

        private void LoadOrders()
        {
            Orders.Clear();
            var list = _orderService.GetAllOrders();
            // Order by date descending as shown in image
            foreach (var item in list.OrderByDescending(o => o.OrderDate))
            {
                Orders.Add(item);
            }
        }

        private void ExecutePrintReport(object obj)
        {
            try 
            {
                string filePath = Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.Desktop), $"BaoCaoDoanhThu_{System.DateTime.Now:ddMMyyyy_HHmmss}.csv");
                
                var sb = new StringBuilder();
                sb.AppendLine("Mã Đơn,Ngày,Khách hàng,Tổng tiền,Thanh toán,Điểm dùng");
                
                foreach(var order in Orders)
                {
                    string customerName = order.Customer != null ? order.Customer.FullName : "Khách lẻ";
                    sb.AppendLine($"{order.Id},{order.OrderDate:dd/MM/yyyy HH:mm},\"{customerName}\",{order.TotalAmount},{order.FinalAmount},{order.PointsUsed}");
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
