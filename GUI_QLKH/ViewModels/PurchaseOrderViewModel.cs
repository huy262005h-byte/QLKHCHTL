using BLL.Services;
using DAL.Entities;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace GUI_QLKH.ViewModels
{
    public class PurchaseOrderViewModel : BaseViewModel
    {
        private readonly PurchaseOrderService _purchaseOrderService;

        public ObservableCollection<PurchaseOrder> Orders { get; set; }

        private int _totalOrdersCount;
        public int TotalOrdersCount
        {
            get => _totalOrdersCount;
            set { _totalOrdersCount = value; OnPropertyChanged(); }
        }

        private decimal _totalImportValue;
        public decimal TotalImportValue
        {
            get => _totalImportValue;
            set { _totalImportValue = value; OnPropertyChanged(); }
        }

        public PurchaseOrderViewModel()
        {
            _purchaseOrderService = new PurchaseOrderService();
            Orders = new ObservableCollection<PurchaseOrder>();
            LoadData();
        }

        private void LoadData()
        {
            var list = _purchaseOrderService.GetAllOrders();
            Orders.Clear();
            foreach (var item in list)
            {
                Orders.Add(item);
            }

            TotalOrdersCount = _purchaseOrderService.GetTotalOrdersCount();
            TotalImportValue = _purchaseOrderService.GetTotalImportValue();
        }
    }
}
