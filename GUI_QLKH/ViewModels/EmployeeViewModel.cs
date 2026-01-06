using BLL.Services;
using DAL.Entities;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using System.Linq;
using System.Collections.Generic;

namespace GUI_QLKH.ViewModels
{
    public class EmployeeViewModel : BaseViewModel
    {
        private readonly EmployeeService _employeeService;
        
        public ObservableCollection<User> Employees { get; set; }

        private User _selectedEmployee;
        public User SelectedEmployee
        {
            get => _selectedEmployee;
            set { _selectedEmployee = value; OnPropertyChanged(); }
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
                FilterEmployees();
            }
        }

        private List<User> _allEmployees;

        public EmployeeViewModel()
        {
            _employeeService = new EmployeeService();
            Employees = new ObservableCollection<User>();

            AddCommand = new RelayCommand(ExecuteAdd);
            EditCommand = new RelayCommand(ExecuteEdit, CanExecuteEdit);

            DeleteCommand = new RelayCommand(ExecuteDelete, CanExecuteEdit);
            SearchCommand = new RelayCommand(o => FilterEmployees());

            LoadData();
        }

        private void LoadData()
        {
            _allEmployees = _employeeService.GetAllEmployees();
            FilterEmployees();
        }

        private void FilterEmployees()
        {
            Employees.Clear();
            if (_allEmployees == null) return;

            var query = _searchText?.ToLower() ?? "";
            var filtered = _allEmployees.Where(u => 
                string.IsNullOrEmpty(query) || 
                u.FullName.ToLower().Contains(query) || 
                u.Username.ToLower().Contains(query));
            
            foreach (var item in filtered) Employees.Add(item);
        }

        private void ExecuteAdd(object obj)
        {
            var win = new GUI_QLKH.Views.AddEmployeeWindow();
            if (win.ShowDialog() == true)
            {
                _employeeService.AddEmployee(win.NewUser, win.Password);
                LoadData();
            }
        }

        private bool CanExecuteEdit(object obj) => SelectedEmployee != null;

        private void ExecuteEdit(object obj)
        {
            if (SelectedEmployee == null) return;

            var win = new GUI_QLKH.Views.AddEmployeeWindow(SelectedEmployee);
            if (win.ShowDialog() == true)
            {
                _employeeService.UpdateEmployee(SelectedEmployee);
                LoadData();
            }
        }

        private void ExecuteDelete(object obj)
        {
            if (SelectedEmployee == null) return;
            
            if (SelectedEmployee.Username == "admin") // Prevent deleting default admin
            {
                 MessageBox.Show("Không thể xóa tài khoản Admin mặc định!", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                 return;
            }

            var result = MessageBox.Show($"Bạn có chắc muốn xóa nhân viên '{SelectedEmployee.FullName}'?", 
                "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            
            if (result == MessageBoxResult.Yes)
            {
                _employeeService.DeleteEmployee(SelectedEmployee.Id);
                LoadData();
            }
        }
    }
}
