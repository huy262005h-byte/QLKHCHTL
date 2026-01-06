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
    public class InventoryStatusViewModel : BaseViewModel
    {
        private readonly ProductService _productService;

        public ObservableCollection<InventoryItem> InventoryItems { get; set; }

        private int _totalItems;
        public int TotalItems
        {
            get => _totalItems;
            set { _totalItems = value; OnPropertyChanged(); }
        }

        private int _totalStock;
        public int TotalStock
        {
            get => _totalStock;
            set { _totalStock = value; OnPropertyChanged(); }
        }

        private int _lowStockCount;
        public int LowStockCount
        {
            get => _lowStockCount;
            set { _lowStockCount = value; OnPropertyChanged(); }
        }

        private decimal _totalValue;
        public decimal TotalValue
        {
            get => _totalValue;
            set { _totalValue = value; OnPropertyChanged(); }
        }

        public ICommand ExportExcelCommand { get; }

        public InventoryStatusViewModel()
        {
            _productService = new ProductService();
            InventoryItems = new ObservableCollection<InventoryItem>();
            ExportExcelCommand = new RelayCommand(ExecuteExportExcel);
            LoadData();
        }

        private void ExecuteExportExcel(object obj)
        {
            try 
            {
                string filePath = Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.Desktop), $"BaoCaoTonKho_{System.DateTime.Now:ddMMyyyy_HHmmss}.csv");
                
                var sb = new StringBuilder();
                sb.AppendLine("Mã SP,Tên Sản Phẩm,Số lượng tồn,Đơn giá,Thành tiền,Trạng thái");
                
                foreach(var item in InventoryItems)
                {
                    sb.AppendLine($"{item.Product.Barcode},\"{item.Product.Name}\",{item.Product.StockQuantity},{item.Product.Price},{item.TotalValue},{item.Status}");
                }

                File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
                
                if (MessageBox.Show($"Đã xuất file thành công tại: {filePath}\nBạn có muốn mở file không?", "Xuất Excel", MessageBoxButton.YesNo, MessageBoxImage.Information) == MessageBoxResult.Yes)
                {
                    Process.Start(filePath);
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất file: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadData()
        {
            var products = _productService.GetAllProducts();
            InventoryItems.Clear();

            int totalStock = 0;
            int lowStock = 0;
            decimal totalVal = 0;

            foreach (var p in products)
            {
                var item = new InventoryItem(p);
                InventoryItems.Add(item);

                totalStock += p.StockQuantity;
                if (item.Status == "Sắp hết" || item.Status == "Hết hàng")
                    lowStock++;
                
                totalVal += (p.Price * p.StockQuantity);
            }

            TotalItems = products.Count;
            TotalStock = totalStock;
            LowStockCount = lowStock;
            TotalValue = totalVal;
        }
    }

    public class InventoryItem
    {
        public Product Product { get; }
        public string Status { get; }
        public string StatusColor { get; }
        public string StatusBgColor { get; }
        public decimal TotalValue => Product.Price * Product.StockQuantity;

        public InventoryItem(Product product)
        {
            Product = product;
            if (product.StockQuantity == 0)
            {
                Status = "Hết hàng";
                StatusColor = "#FF4D4F"; // Red
                StatusBgColor = "#FFF1F0";
            }
            else if (product.StockQuantity < 20)
            {
                Status = "Sắp hết";
                StatusColor = "#FA8C16"; // Orange
                StatusBgColor = "#FFF7E6";
            }
            else
            {
                Status = "An toàn";
                StatusColor = "#52C41A"; // Green
                StatusBgColor = "#E6F7FF"; // Blue-ish or Green-ish light
            }
        }
    }
}
