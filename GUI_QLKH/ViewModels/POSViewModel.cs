using BLL.Services;
using DAL.Entities;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace GUI_QLKH.ViewModels
{
    public class POSViewModel : BaseViewModel
    {
        private readonly ProductService _productService;
        private readonly OrderService _orderService;
        private readonly CustomerService _customerService;
        private readonly PromotionService _promotionService;
        private string _searchQuery;
        private string _customerPhone;
        private Customer _selectedCustomer;
        private string _promoCode;
        private decimal _totalAmount;
        private decimal _discountAmount;
        private decimal _finalAmount;
        private int _pointsBalance;
        private bool _usePoints;
        private int _pointsToUse;
        private decimal _pointsDiscountAmount;

        public ObservableCollection<Order> PendingOrders { get; set; }
        public ObservableCollection<Order> AllOrders { get; set; }

        public ICommand ApproveOrderCommand { get; }
        public ICommand RejectOrderCommand { get; }
        public ICommand RefreshCommand { get; }

        public int PointsBalance
        {
            get => _pointsBalance;
            set { _pointsBalance = value; OnPropertyChanged(); }
        }

        public bool UsePoints
        {
            get => _usePoints;
            set 
            { 
                _usePoints = value; 
                OnPropertyChanged();
                CalculatePointsDiscount();
            }
        }

        public int PointsToUse
        {
            get => _pointsToUse;
            set { _pointsToUse = value; OnPropertyChanged(); }
        }

        public decimal PointsDiscountAmount
        {
            get => _pointsDiscountAmount;
            set { _pointsDiscountAmount = value; OnPropertyChanged(); CalculateFinal(); }
        }

        public string SearchQuery
        {
            get => _searchQuery;
            set { _searchQuery = value; OnPropertyChanged(); SearchProducts(); }
        }

        public string CustomerPhone
        {
            get => _customerPhone;
            set { _customerPhone = value; OnPropertyChanged(); }
        }

        public Customer SelectedCustomer
        {
            get => _selectedCustomer;
            set { _selectedCustomer = value; OnPropertyChanged(); OnPropertyChanged(nameof(HasCustomer)); }
        }

        public bool HasCustomer => SelectedCustomer != null;

        public string PromoCode
        {
            get => _promoCode;
            set { _promoCode = value; OnPropertyChanged(); }
        }

        public decimal TotalAmount
        {
            get => _totalAmount;
            set { _totalAmount = value; OnPropertyChanged(); CalculateFinal(); }
        }

        public decimal DiscountAmount
        {
            get => _discountAmount;
            set { _discountAmount = value; OnPropertyChanged(); CalculateFinal(); }
        }

        public decimal FinalAmount
        {
            get => _finalAmount;
            set { _finalAmount = value; OnPropertyChanged(); }
        }

        public ObservableCollection<Product> Products { get; set; }
        public ObservableCollection<OrderDetail> Cart { get; set; }

        public ICommand AddToCartCommand { get; }
        public ICommand CheckoutCommand { get; }
        public ICommand SearchCustomerCommand { get; }
        public ICommand ApplyPromoCommand { get; }
        public ICommand LogoutCommand { get; }

        public POSViewModel()
        {
            _productService = new ProductService();
            _orderService = new OrderService();
            _customerService = new CustomerService();
            _promotionService = new PromotionService();
            
            Products = new ObservableCollection<Product>(_productService.GetAllProducts());
            Cart = new ObservableCollection<OrderDetail>();
            
            PendingOrders = new ObservableCollection<Order>();
            AllOrders = new ObservableCollection<Order>();

            LoadPendingOrders();
            LoadHistory();
            
            AddToCartCommand = new RelayCommand(ExecuteAddToCart);
            CheckoutCommand = new RelayCommand(ExecuteCheckout);
            SearchCustomerCommand = new RelayCommand(ExecuteSearchCustomer);
            ApplyPromoCommand = new RelayCommand(ExecuteApplyPromo);
            LogoutCommand = new RelayCommand(ExecuteLogout);
            
            ApproveOrderCommand = new RelayCommand(ExecuteApproveOrder);
            RejectOrderCommand = new RelayCommand(ExecuteRejectOrder);
            RefreshCommand = new RelayCommand(o => { LoadPendingOrders(); LoadHistory(); });
        }

        private void ExecuteLogout(object parameter)
        {
            App.CurrentUser = null;
            var loginWin = new Views.LoginWindow();
            loginWin.Show();

            if (parameter is System.Windows.Window win) win.Close();
        }

        private void ExecuteSearchCustomer(object obj)
        {
            var customer = _customerService.GetCustomerByPhone(CustomerPhone);
            if (customer != null)
            {
                SelectedCustomer = customer;
                PointsBalance = customer.Points;
                System.Windows.MessageBox.Show($"Tìm thấy khách hàng: {customer.FullName} ({customer.MembershipLevel}) - Điểm: {customer.Points}", "Thông báo");
            }
            else
            {
                System.Windows.MessageBox.Show("Không tìm thấy khách hàng với số điện thoại này.", "Thông báo");
                SelectedCustomer = null;
                PointsBalance = 0;
            }
        }

        private void ExecuteApplyPromo(object obj)
        {
            if (string.IsNullOrWhiteSpace(PromoCode)) return;
            string level = SelectedCustomer?.MembershipLevel ?? "Guest";
            var promo = _promotionService.ValidateCode(PromoCode, level);
            
            if (promo != null)
            {
                DiscountAmount = (TotalAmount * promo.DiscountPercentage) / 100;
                if (DiscountAmount > promo.MaxDiscountAmount) DiscountAmount = promo.MaxDiscountAmount;
                System.Windows.MessageBox.Show($"Áp dụng mã thành công: Giảm {promo.DiscountPercentage}%", "Thông báo");
            }
            else
            {
                System.Windows.MessageBox.Show("Mã giảm giá không hợp lệ hoặc không áp dụng cho hạng thành viên của bạn.", "Lỗi");
                DiscountAmount = 0;
            }
        }

        private void CalculatePointsDiscount()
        {
            if (UsePoints && PointsBalance > 0)
            {
                // Logic: Max redeemable points should not exceed TotalAmount / 1000
                // 1 Point = 1000 VND
                int maxRedeemablePoints = (int)(TotalAmount / 1000);
                
                // Effective points to use is Min(Balance, MaxRedeemable)
                PointsToUse = System.Math.Min(PointsBalance, maxRedeemablePoints);
                
                PointsDiscountAmount = PointsToUse * 1000;
            }
            else
            {
                PointsToUse = 0;
                PointsDiscountAmount = 0;
            }
        }

        private void CalculateFinal()
        {
            FinalAmount = TotalAmount - DiscountAmount - PointsDiscountAmount;
            if (FinalAmount < 0) FinalAmount = 0;
        }

        private void SearchProducts()
        {
            var results = _productService.SearchProducts(SearchQuery ?? "");
            Products.Clear();
            foreach (var p in results) Products.Add(p);
        }

        private void ExecuteAddToCart(object parameter)
        {
            if (parameter is Product product)
            {
                var existing = Cart.FirstOrDefault(d => d.ProductId == product.Id);
                if (existing != null)
                {
                    existing.Quantity++;
                    existing.SubTotal = existing.Quantity * existing.UnitPrice;
                }
                else
                {
                    Cart.Add(new OrderDetail { ProductId = product.Id, Product = product, Quantity = 1, UnitPrice = product.Price, SubTotal = product.Price });
                }
                UpdateTotal();
            }
        }

        private void UpdateTotal()
        {
            TotalAmount = Cart.Sum(d => d.SubTotal);
            // Re-calculate points discount if total changes
            if (UsePoints) CalculatePointsDiscount();
            else CalculateFinal();
        }

        private void ExecuteCheckout(object parameter)
        {
            if (Cart.Count == 0)
            {
                System.Windows.MessageBox.Show("Giỏ hàng trống!", "Lỗi");
                return;
            }

            var order = new Order
            {
                OrderDate = System.DateTime.Now,
                CustomerId = SelectedCustomer?.Id,
                TotalAmount = TotalAmount,
                DiscountAmount = DiscountAmount,
                FinalAmount = FinalAmount,
                Status = "Completed",
                EmployeeId = 1, // Default for demo
                OrderDetails = Cart.ToList()
            };

            foreach (var detail in order.OrderDetails)
            {
                detail.Product = null; // Prevent EF from trying to re-insert product
            }

            try
            {
                _orderService.CreateOrder(order, PointsToUse);

                // Decrement promotion quantity
                if (!string.IsNullOrWhiteSpace(PromoCode))
                {
                    _promotionService.UsePromotion(PromoCode);
                }

                System.Windows.MessageBox.Show($"Thanh toán thành công! Mã đơn: {order.Id}", "Thông báo");

                // Refresh customer to see points
                if (SelectedCustomer != null)
                {
                    var updatedCustomer = _customerService.GetCustomerByIdentity(SelectedCustomer.PhoneNumber);
                    if (updatedCustomer != null)
                    {
                        SelectedCustomer = updatedCustomer;
                        if (updatedCustomer != null)
                        {
                            SelectedCustomer = updatedCustomer;
                            PointsBalance = updatedCustomer.Points;
                        }
                    }

                    // Reset points toggle
                    UsePoints = false;

                    Cart.Clear();
                    UpdateTotal();
                }
            }
            catch (System.Exception ex)
            {
                System.Windows.MessageBox.Show("Lỗi khi thanh toán: " + ex.Message, "Lỗi");
            }
        }
        private void LoadPendingOrders()
        {
            var orders = _orderService.GetAllOrders().Where(o => o.Status == "Pending").OrderByDescending(o => o.OrderDate);
            PendingOrders.Clear();
            foreach (var o in orders) PendingOrders.Add(o);
        }

        private void LoadHistory()
        {
            var orders = _orderService.GetAllOrders().OrderByDescending(o => o.OrderDate);
            AllOrders.Clear();
            foreach (var o in orders) AllOrders.Add(o);
        }

        private void ExecuteApproveOrder(object obj)
        {
            if (obj is Order order)
            {
                try 
                {
                    // Use OrderService to update status to ensure context consistency
                    int? employeeId = App.CurrentUser?.Id ?? 1;
                    _orderService.UpdateOrderStatus(order.Id, "Completed", employeeId);
                    
                    System.Windows.MessageBox.Show("Đã duyệt đơn hàng!", "Thành công");
                    
                    // Refresh lists
                    LoadPendingOrders();
                    LoadHistory();
                }
                catch (System.Exception ex)
                {
                    System.Windows.MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void ExecuteRejectOrder(object obj)
        {
            if (obj is Order order)
            {
                if (System.Windows.MessageBox.Show("Bạn chắc chắn muốn hủy đơn này?", "Xác nhận", System.Windows.MessageBoxButton.YesNo) == System.Windows.MessageBoxResult.Yes)
                {
                    try
                    {
                        _orderService.CancelOrder(order.Id);
                        
                        // Refresh lists
                        LoadPendingOrders();
                        LoadHistory();
                        
                        System.Windows.MessageBox.Show("Đã hủy đơn hàng và hoàn lại kho.", "Thông báo");
                    }
                    catch (System.Exception ex)
                    {
                        System.Windows.MessageBox.Show("Lỗi hủy đơn: " + ex.Message, "Lỗi");
                    }
                }
            }
        }
    }
}
