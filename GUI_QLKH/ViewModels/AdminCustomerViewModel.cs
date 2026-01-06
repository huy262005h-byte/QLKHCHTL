using BLL.Services;
using DAL.Entities;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using System.Linq;
using System.Collections.Generic;

namespace GUI_QLKH.ViewModels
{
    public class AdminCustomerViewModel : BaseViewModel
    {
        private readonly CustomerService _customerService;

        public ObservableCollection<Customer> Customers { get; set; }

        private Customer _selectedCustomer;
        public Customer SelectedCustomer
        {
            get => _selectedCustomer;
            set { _selectedCustomer = value; OnPropertyChanged(); }
        }

        public ICommand AddCommand { get; set; }
        public ICommand EditCommand { get; set; }


        public ICommand DeleteCommand { get; set; }
        public ICommand SearchCommand { get; set; }

        private string _searchText;
        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();
                FilterCustomers();
            }
        }

        private List<Customer> _allCustomers;

        public AdminCustomerViewModel()
        {
            _customerService = new CustomerService();
            Customers = new ObservableCollection<Customer>();

            AddCommand = new RelayCommand(ExecuteAdd);
            EditCommand = new RelayCommand(ExecuteEdit, CanExecuteEdit);

            DeleteCommand = new RelayCommand(ExecuteDelete, CanExecuteEdit);
            SearchCommand = new RelayCommand(o => FilterCustomers());

            LoadData();
        }

        private void LoadData()
        {
            _allCustomers = _customerService.GetAllCustomers();
            FilterCustomers();
        }

        private void FilterCustomers()
        {
            Customers.Clear();
            if (_allCustomers == null) return;

            var query = _searchText?.ToLower() ?? "";
            var filtered = _allCustomers.Where(c => 
                string.IsNullOrEmpty(query) || 
                c.FullName.ToLower().Contains(query) || 
                c.PhoneNumber.Contains(query));

            foreach (var item in filtered) Customers.Add(item);
        }

        private void ExecuteAdd(object obj)
        {
            var win = new GUI_QLKH.Views.AddCustomerWindow();
            if (win.ShowDialog() == true)
            {
                _customerService.AddOrUpdateCustomer(win.NewCustomer);
                LoadData();
            }
        }

        private bool CanExecuteEdit(object obj) => SelectedCustomer != null;

        private void ExecuteEdit(object obj)
        {
            if (SelectedCustomer == null) return;

            var win = new GUI_QLKH.Views.AddCustomerWindow(SelectedCustomer);
            if (win.ShowDialog() == true)
            {
                _customerService.AddOrUpdateCustomer(win.NewCustomer);
                LoadData();
            }
        }

        private void ExecuteDelete(object obj)
        {
            if (SelectedCustomer == null) return;

            var result = MessageBox.Show($"Bạn có chắc muốn xóa khách hàng '{SelectedCustomer.FullName}'?", 
                "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            
            if (result == MessageBoxResult.Yes)
            {
                _customerService.DeleteCustomer(SelectedCustomer.Id);
                LoadData();
            }
        }
    }
}
