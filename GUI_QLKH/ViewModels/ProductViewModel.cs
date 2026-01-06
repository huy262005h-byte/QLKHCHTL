using BLL.Services;
using DAL.Entities;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace GUI_QLKH.ViewModels
{
    public class ProductViewModel : BaseViewModel
    {
        private readonly ProductService _productService;
        private readonly CategoryService _categoryService;

        public ObservableCollection<Product> Products { get; set; }
        public ObservableCollection<Category> Categories { get; set; }

        private Product _selectedProduct;
        public Product SelectedProduct
        {
            get => _selectedProduct;
            set { _selectedProduct = value; OnPropertyChanged(); }
        }

        private string _searchText;
        public string SearchText
        {
            get => _searchText;
            set 
            { 
                _searchText = value; 
                OnPropertyChanged();
                FilterProducts();
            }
        }

        public ICommand AddCommand { get; set; }
        public ICommand ScanAddCommand { get; set; }
        public ICommand EditCommand { get; set; }
        public ICommand DeleteCommand { get; set; }
        public ICommand SearchCommand { get; set; }

        private System.Collections.Generic.List<Product> _allProducts;

        public ProductViewModel()
        {
            _productService = new ProductService();
            _categoryService = new CategoryService();
            Products = new ObservableCollection<Product>();
            Categories = new ObservableCollection<Category>();

            AddCommand = new RelayCommand(ExecuteAdd);
            ScanAddCommand = new RelayCommand(ExecuteScanAdd);
            EditCommand = new RelayCommand(ExecuteEdit, CanExecuteEdit);
            DeleteCommand = new RelayCommand(ExecuteDelete, CanExecuteEdit);
            SearchCommand = new RelayCommand(o => FilterProducts());

            LoadData();
        }

        private void ExecuteScanAdd(object obj)
        {
            var scanWin = new GUI_QLKH.Views.ScanBarcodeWindow();
            if (scanWin.ShowDialog() == true)
            {
                string barcode = scanWin.ScannedBarcode;
                
                // Check if exists
                var existing = _allProducts.FirstOrDefault(p => p.Barcode == barcode);
                if (existing != null)
                {
                    var res = MessageBox.Show($"Sản phẩm có mã '{barcode}' đã tồn tại: {existing.Name}\nBạn có muốn cập nhật sản phẩm này không?", 
                        "Sản phẩm đã tồn tại", MessageBoxButton.YesNo, MessageBoxImage.Question);
                    
                    if (res == MessageBoxResult.Yes)
                    {
                        SelectedProduct = existing;
                        ExecuteEdit(null);
                    }
                    return;
                }

                // Open Add Window with barcode
                var win = new GUI_QLKH.Views.AddProductWindow(Categories.ToList(), null, barcode);
                if (win.ShowDialog() == true)
                {
                    _productService.AddProduct(win.NewProduct);
                    LoadData();
                }
            }
        }

        private void LoadData()
        {
            var cats = _categoryService.GetAllCategories();
            Categories.Clear();
            foreach (var c in cats) Categories.Add(c);

            _allProducts = _productService.GetAllProducts();
            FilterProducts();
        }

        private void FilterProducts()
        {
            Products.Clear();
            if (_allProducts == null) return;

            var query = _searchText?.ToLower() ?? "";
            var filtered = _allProducts.Where(p => 
                string.IsNullOrEmpty(query) || 
                p.Name.ToLower().Contains(query) || 
                (p.Barcode != null && p.Barcode.Contains(query))
            );

            foreach (var item in filtered)
            {
                // Ensure Category is loaded if lazy loading is off, but EF lazy loading should handle it 
                // However, caching context issue might arise if not attentive. 
                // For this logic, we rely on the Navigation Property being populated.
                Products.Add(item);
            }
        }

        private void ExecuteAdd(object obj)
        {
            var win = new GUI_QLKH.Views.AddProductWindow(Categories.ToList());
            if (win.ShowDialog() == true)
            {
                _productService.AddProduct(win.NewProduct);
                LoadData();
            }
        }

        private bool CanExecuteEdit(object obj) => SelectedProduct != null;

        private void ExecuteEdit(object obj)
        {
            if (SelectedProduct == null) return;

            var win = new GUI_QLKH.Views.AddProductWindow(Categories.ToList(), SelectedProduct);
            if (win.ShowDialog() == true)
            {
                _productService.UpdateProduct(SelectedProduct);
                LoadData();
            }
        }

        private void ExecuteDelete(object obj)
        {
            if (SelectedProduct == null) return;

            var result = MessageBox.Show($"Bạn có chắc muốn xóa sản phẩm '{SelectedProduct.Name}'?", 
                "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            
            if (result == MessageBoxResult.Yes)
            {
                _productService.DeleteProduct(SelectedProduct.Id);
                LoadData();
            }
        }
    }
}
