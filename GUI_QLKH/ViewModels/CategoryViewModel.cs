using BLL.Services;
using DAL.Entities;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace GUI_QLKH.ViewModels
{
    public class CategoryViewModel : BaseViewModel
    {
        private readonly CategoryService _categoryService;

        public ObservableCollection<Category> Categories { get; set; }

        private Category _selectedCategory;
        public Category SelectedCategory
        {
            get => _selectedCategory;
            set { _selectedCategory = value; OnPropertyChanged(); }
        }

        public ICommand AddCommand { get; set; }
        public ICommand EditCommand { get; set; }
        public ICommand DeleteCommand { get; set; }

        public CategoryViewModel()
        {
            _categoryService = new CategoryService();
            Categories = new ObservableCollection<Category>();

            AddCommand = new RelayCommand(ExecuteAdd);
            EditCommand = new RelayCommand(ExecuteEdit, CanExecuteEdit);
            DeleteCommand = new RelayCommand(ExecuteDelete, CanExecuteEdit);

            LoadCategories();
        }

        private void LoadCategories()
        {
            Categories.Clear();
            var list = _categoryService.GetAllCategories();
            foreach (var item in list) Categories.Add(item);
        }

        private void ExecuteAdd(object obj)
        {
            // Simple generic dialog approach for now or specialized window
            // Since we need a simple input, let's create a AddCategoryWindow
            var win = new GUI_QLKH.Views.AddCategoryWindow();
            if (win.ShowDialog() == true)
            {
                var newCat = new Category { Name = win.CategoryName };
                _categoryService.AddCategory(newCat);
                LoadCategories();
            }
        }

        private bool CanExecuteEdit(object obj) => SelectedCategory != null;

        private void ExecuteEdit(object obj)
        {
            if (SelectedCategory == null) return;

            var win = new GUI_QLKH.Views.AddCategoryWindow(SelectedCategory);
            if (win.ShowDialog() == true)
            {
                SelectedCategory.Name = win.CategoryName;
                _categoryService.UpdateCategory(SelectedCategory);
                LoadCategories();
            }
        }

        private void ExecuteDelete(object obj)
        {
            if (SelectedCategory == null) return;
            
            var result = MessageBox.Show($"Bạn có chắc muốn xóa danh mục '{SelectedCategory.Name}'? Sản phẩm trong danh mục này sẽ bị ảnh hưởng.", 
                "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            
            if (result == MessageBoxResult.Yes)
            {
                _categoryService.DeleteCategory(SelectedCategory.Id);
                LoadCategories();
            }
        }
    }
}
