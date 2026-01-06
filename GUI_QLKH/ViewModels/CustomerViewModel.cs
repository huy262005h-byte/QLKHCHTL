using System;
using System.Windows;
using GUI_QLKH.Views;
using GUI_QLKH.Views.UserControls;
using BLL.Services;
using DAL.Entities;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Linq;
using System.Collections.Generic;

namespace GUI_QLKH.ViewModels
{
    public class CustomerViewModel : BaseViewModel
    {
        private readonly AIService _aiService;
        private readonly ProductService _productService;
        private readonly CustomerService _customerService;
        
        public ChatViewModel ChatVM { get; set; }
        private bool _isChatOpen;
        public bool IsChatOpen
        {
            get => _isChatOpen;
            set { _isChatOpen = value; OnPropertyChanged(); }
        }
        public ICommand ToggleChatCommand { get; }
        private Customer _currentCustomer;

        // Shopping Cart
        public class CartItem : BaseViewModel
        {
            private int _quantity;
            public Product Product { get; set; }
            public int Quantity
            {
                get => _quantity;
                set { _quantity = value; OnPropertyChanged(); OnPropertyChanged(nameof(SubTotal)); }
            }
            public decimal SubTotal => (Product?.Price ?? 0) * Quantity;
        }

        public ObservableCollection<Product> Products { get; set; }
        public ObservableCollection<CartItem> CartItems { get; set; }
        
        private string _searchQuery;
        public string SearchQuery
        {
            get => _searchQuery;
            set
            {
                _searchQuery = value;
                OnPropertyChanged();
                FilterProducts();
            }
        }
        
        public bool HasCartItems => CartItems != null && CartItems.Count > 0;
        public decimal CartTotal => CartItems?.Sum(i => i.SubTotal) ?? 0;

        // Promo Code Properties
        private string _promoCode;
        private decimal _discountAmount;

        public string PromoCode
        {
            get => _promoCode;
            set { _promoCode = value; OnPropertyChanged(); }
        }

        public decimal DiscountAmount
        {
            get => _discountAmount;
            set { _discountAmount = value; OnPropertyChanged(); OnPropertyChanged(nameof(FinalAmount)); OnPropertyChanged(nameof(HasDiscount)); }
        }

        public decimal FinalAmount => CartTotal - DiscountAmount;
        public bool HasDiscount => DiscountAmount > 0;

        public ICommand AddToCartCommand { get; }
        public ICommand RemoveFromCartCommand { get; }
        public ICommand IncreaseQuantityCommand { get; }
        public ICommand DecreaseQuantityCommand { get; }
        public ICommand CheckoutCommand { get; }
        public ICommand ApplyPromoCommand { get; }

        private string _aiMessage;
        private string _aiResponse;
        private bool _isAiTyping;

        public Customer CurrentCustomer
        {
            get => _currentCustomer;
            set { _currentCustomer = value; OnPropertyChanged(); }
        }

        public string AiMessage
        {
            get => _aiMessage;
            set { _aiMessage = value; OnPropertyChanged(); }
        }

        public string AiResponse
        {
            get => _aiResponse;
            set { _aiResponse = value; OnPropertyChanged(); }
        }

        public bool IsAiTyping
        {
            get => _isAiTyping;
            set { _isAiTyping = value; OnPropertyChanged(); }
        }

        public ObservableCollection<string> ChatHistory { get; set; }

        public ICommand SendAiMessageCommand { get; }
        public ICommand LogoutCommand { get; }

        public string DisplayInitial => !string.IsNullOrEmpty(CurrentCustomer?.FullName) ? CurrentCustomer.FullName.Substring(0, 1).ToUpper() : "U";
        public string DisplayContact => CurrentCustomer?.Email ?? CurrentCustomer?.PhoneNumber ?? "...";

        private object _currentView;
        public object CurrentView
        {
            get => _currentView;
            set { _currentView = value; OnPropertyChanged(); }
        }

        public ObservableCollection<Order> CustomerOrders { get; set; }
        public ObservableCollection<Promotion> CustomerOffers { get; set; }

        public bool HasOrders => CustomerOrders != null && CustomerOrders.Count > 0;
        public bool HasOffers => CustomerOffers != null && CustomerOffers.Count > 0;

        public ICommand NavigateCommand { get; }
        public ICommand UpdateProfileCommand { get; }
        public ICommand ChangePasswordCommand { get; }
        public ICommand CopyCodeCommand { get; }
        public ICommand UploadAvatarCommand { get; }

        public string AvatarSource
        {
            get
            {
                if (!string.IsNullOrEmpty(CurrentCustomer?.AvatarPath) && System.IO.File.Exists(CurrentCustomer.AvatarPath))
                {
                    return CurrentCustomer.AvatarPath;
                }
                return null;
            }
        }

        public bool HasAvatar => !string.IsNullOrEmpty(AvatarSource);

        public CustomerViewModel()
        {
            _aiService = new AIService();
            _productService = new ProductService();
            
            ChatHistory = new ObservableCollection<string>();
            CustomerOrders = new ObservableCollection<Order>();
            CustomerOffers = new ObservableCollection<Promotion>();
            
            Products = new ObservableCollection<Product>();
            CartItems = new ObservableCollection<CartItem>();

            // Load customer
            LoadCustomerData();
            LoadProducts();

            // Commands
            SendAiMessageCommand = new RelayCommand(async (obj) => await ExecuteSendAiMessage());
            LogoutCommand = new RelayCommand(ExecuteLogout);
            NavigateCommand = new RelayCommand(ExecuteNavigate);
            UpdateProfileCommand = new RelayCommand(ExecuteUpdateProfile);
            ChangePasswordCommand = new RelayCommand(ExecuteChangePassword);
            CopyCodeCommand = new RelayCommand(ExecuteCopyCode);
            UploadAvatarCommand = new RelayCommand(ExecuteUploadAvatar);

            // Shopping Commands
            AddToCartCommand = new RelayCommand(ExecuteAddToCart);
            RemoveFromCartCommand = new RelayCommand(ExecuteRemoveFromCart);
            IncreaseQuantityCommand = new RelayCommand(ExecuteIncreaseQuantity);
            DecreaseQuantityCommand = new RelayCommand(ExecuteDecreaseQuantity);
            ApplyPromoCommand = new RelayCommand(ExecuteApplyPromo);
            CheckoutCommand = new RelayCommand(ExecuteCheckout);
            
            // AI Chat Init
            ChatVM = new ChatViewModel();
            ToggleChatCommand = new RelayCommand(o => 
            {
                IsChatOpen = !IsChatOpen;
            });
            ChatVM.CloseChatCommand = ToggleChatCommand; // Bind close action

            // Default View
            CurrentView = new CustomerHomeView();
        }

        private void ExecuteUploadAvatar(object obj)
        {
            var openFileDialog = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "Image files (*.png;*.jpeg;*.jpg)|*.png;*.jpeg;*.jpg|All files (*.*)|*.*"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    string sourcePath = openFileDialog.FileName;
                    string imagesDir = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", "Avatars");
                    
                    if (!System.IO.Directory.Exists(imagesDir))
                        System.IO.Directory.CreateDirectory(imagesDir);

                    string fileName = $"avatar_{CurrentCustomer.Id}_{DateTime.Now.Ticks}{System.IO.Path.GetExtension(sourcePath)}";
                    string destPath = System.IO.Path.Combine(imagesDir, fileName);

                    System.IO.File.Copy(sourcePath, destPath, true);

                    CurrentCustomer.AvatarPath = destPath;
                    
                    var service = new CustomerService();
                    service.AddOrUpdateCustomer(CurrentCustomer);
                    
                    OnPropertyChanged(nameof(CurrentCustomer));
                    OnPropertyChanged(nameof(AvatarSource));
                    OnPropertyChanged(nameof(HasAvatar));

                    MessageBox.Show("Cập nhật ảnh đại diện thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show("Lỗi khi tải ảnh: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void LoadCustomerData()
        {
            var customerService = new CustomerService();
            if (App.CurrentUser != null)
            {
                CurrentCustomer = customerService.GetCustomerByIdentity(App.CurrentUser.Username);
                
                // Fallback attempt with phone if username lookup fails (just in case)
                if (CurrentCustomer == null)
                {
                     CurrentCustomer = customerService.GetCustomerByPhone(App.CurrentUser.Username);
                }
            }

            if (CurrentCustomer == null)
            {
                // Fallback for demo
                CurrentCustomer = new Customer 
                { 
                    Id = 0,
                    FullName = "Khách hàng Demo", 
                    MembershipLevel = "Mới",
                    Points = 0
                };
            }

            // Load extra data
            LoadOrders();
            LoadOffers();
        }

        private void LoadOrders()
        {
            if (CurrentCustomer == null || CurrentCustomer.Id == 0) return;
            
            var orderService = new OrderService();
            var orders = orderService.GetOrdersByCustomerId(CurrentCustomer.Id);
            CustomerOrders.Clear();
            foreach (var order in orders) CustomerOrders.Add(order);
            OnPropertyChanged(nameof(HasOrders));
        }

        private void LoadOffers()
        {
            var promoService = new PromotionService();
            var allPromos = promoService.GetActivePromotions();
            
            CustomerOffers.Clear();
            foreach (var p in allPromos)
            {
                // Check if eligible
                if (p.TargetMembershipLevel == "All" || 
                   (CurrentCustomer != null && p.TargetMembershipLevel == CurrentCustomer.MembershipLevel))
                {
                    CustomerOffers.Add(p);
                }
            }
            OnPropertyChanged(nameof(HasOffers));
        }

        private void ExecuteNavigate(object parameter)
        {
            string viewName = parameter as string;
            switch (viewName)
            {
                case "Home": 
                case "Trang chủ":
                    CurrentView = new CustomerHomeView(); 
                    break;
                case "Shopping": 
                case "Mua hàng":
                    CurrentView = new CustomerShoppingView(); 
                    break;
                case "Profile": 
                case "Tài khoản":
                case "Thông tin tài khoản":
                    CurrentView = new CustomerProfileView(); 
                    break;
                case "Orders":
                case "Đơn hàng":
                case "Lịch sử đơn hàng": 
                    LoadOrders(); 
                    CurrentView = new CustomerOrdersView(); 
                    break;
                case "Offers": 
                case "Ưu đãi":
                case "Kho ưu đãi":
                    LoadOffers(); 
                    CurrentView = new CustomerOffersView(); 
                    break;
            }
        }

        private void ExecuteUpdateProfile(object parameter)
        {
            try
            {
                if (CurrentCustomer == null) return;

                var service = new CustomerService();
                service.AddOrUpdateCustomer(CurrentCustomer);
                MessageBox.Show("Cập nhật thông tin thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ExecuteChangePassword(object parameter)
        {
            var passwordBox = parameter as System.Windows.Controls.PasswordBox;
            if (passwordBox == null) return;

            string newPass = passwordBox.Password;
            if (string.IsNullOrWhiteSpace(newPass))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu mới!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                if (CurrentCustomer != null)
                {
                    if (CurrentCustomer != null)
                    {
                        CurrentCustomer.PasswordHash = BLL.Utils.BCrypt.HashPassword(newPass);
                        var service = new CustomerService();
                        service.AddOrUpdateCustomer(CurrentCustomer);
                        MessageBox.Show("Đổi mật khẩu thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                        passwordBox.Password = ""; // Clear
                    }
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Lỗi đổi mật khẩu: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ExecuteCopyCode(object parameter)
        {
            string code = parameter as string;
            if (!string.IsNullOrEmpty(code))
            {
                Clipboard.SetText(code);
                MessageBox.Show($"Đã sao chép mã: {code}", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void ExecuteLogout(object parameter)
        {
            App.CurrentUser = null;
            var loginWin = new LoginWindow();
            loginWin.Show();

            if (parameter is Window win) win.Close();
        }

        private void LoadProducts()
        {
            var all = _productService.GetAllProducts();
            Products.Clear();
            foreach (var p in all) Products.Add(p);
        }

        private void FilterProducts()
        {
            if (string.IsNullOrWhiteSpace(SearchQuery))
            {
                LoadProducts();
                return;
            }
            
            var results = _productService.SearchProducts(SearchQuery);
            Products.Clear();
            foreach (var p in results) Products.Add(p);
        }

        private void ExecuteAddToCart(object obj)
        {
            if (obj is Product p)
            {
                var existing = CartItems.FirstOrDefault(i => i.Product.Id == p.Id);
                if (existing != null)
                {
                    existing.Quantity++;
                }
                else
                {
                    CartItems.Add(new CartItem { Product = p, Quantity = 1 });
                }
                UpdateCartUI();
            }
        }

        private void ExecuteRemoveFromCart(object obj)
        {
            if (obj is CartItem item)
            {
                CartItems.Remove(item);
                UpdateCartUI();
            }
        }

        private void ExecuteIncreaseQuantity(object obj)
        {
            if (obj is CartItem item)
            {
                item.Quantity++;
                UpdateCartUI();
            }
        }

        private void ExecuteDecreaseQuantity(object obj)
        {
            if (obj is CartItem item)
            {
                if (item.Quantity > 1)
                {
                    item.Quantity--;
                }
                else
                {
                    CartItems.Remove(item);
                }
                UpdateCartUI();
            }
        }

        private void ExecuteApplyPromo(object obj)
        {
            if (string.IsNullOrWhiteSpace(PromoCode)) return;

            var promoService = new PromotionService();
            string level = CurrentCustomer?.MembershipLevel ?? "Guest";
            var promo = promoService.ValidateCode(PromoCode, level);

            if (promo != null)
            {
                DiscountAmount = (CartTotal * promo.DiscountPercentage) / 100;
                if (DiscountAmount > promo.MaxDiscountAmount) DiscountAmount = promo.MaxDiscountAmount;
                
                MessageBox.Show($"Áp dụng mã thành công: Giảm {promo.DiscountPercentage}%", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                UpdateCartUI();
            }
            else
            {
                MessageBox.Show("Mã giảm giá không hợp lệ hoặc không áp dụng cho hạng thành viên của bạn.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                DiscountAmount = 0;
                UpdateCartUI();
            }
        }

        private void UpdateCartUI()
        {
            OnPropertyChanged(nameof(CartItems));
            OnPropertyChanged(nameof(HasCartItems));
            OnPropertyChanged(nameof(CartTotal));
            OnPropertyChanged(nameof(FinalAmount));
            OnPropertyChanged(nameof(HasDiscount));
        }

        private void ExecuteCheckout(object obj)
        {
            if (!HasCartItems || CurrentCustomer == null) return;

            try
            {
                var orderService = new OrderService();
                
                // Create Order
                var newOrder = new Order
                {
                    CustomerId = CurrentCustomer.Id,
                    EmployeeId = 1, // ASSUMPTION: Valid ID. In real app, might need a generic 'Online' system user or nullable.
                    OrderDate = DateTime.Now,
                    TotalAmount = CartTotal,
                    DiscountAmount = DiscountAmount,
                    FinalAmount = FinalAmount,
                    PointsUsed = 0,
                    Status = "Pending", // IMPORTANT: Online order status
                    OrderDetails = new List<OrderDetail>()
                };

                foreach (var item in CartItems)
                {
                    newOrder.OrderDetails.Add(new OrderDetail
                    {
                        ProductId = item.Product.Id,
                        Quantity = item.Quantity,
                        UnitPrice = item.Product.Price,
                        SubTotal = item.SubTotal
                    });
                }
                
                // Save Order
                orderService.CreateOrder(newOrder);
                
                // Use promotion if valid
                if (DiscountAmount > 0 && !string.IsNullOrEmpty(PromoCode))
                {
                     var promoService = new PromotionService();
                     promoService.UsePromotion(PromoCode);
                }

                MessageBox.Show("Đặt hàng thành công! Đơn hàng đang chờ nhân viên xác nhận.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                
                CartItems.Clear();
                PromoCode = "";
                DiscountAmount = 0;
                UpdateCartUI();
                LoadOrders(); // Refresh history
            }
            catch (Exception ex)
            {
                 MessageBox.Show("Lỗi đặt hàng: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ... Existing AI Methods ...
        private async Task ExecuteSendAiMessage()
        {
            if (string.IsNullOrWhiteSpace(AiMessage)) return;

            string userMsg = AiMessage;
            ChatHistory.Add("Hà: " + userMsg);
            AiMessage = "";
            IsAiTyping = true;

            string response = await _aiService.GetAIResponse(userMsg);
            IsAiTyping = false;
            ChatHistory.Add("AI: " + response);
        }
    }
}
