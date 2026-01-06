using System;
using System.Windows;
using BLL.Services;
using DAL.Entities;

namespace GUI_QLKH.Views
{
    public partial class RegisterWindow : Window
    {
        private readonly AuthService _authService;

        public RegisterWindow()
        {
            InitializeComponent();
            _authService = new AuthService();
        }

        public DAL.Entities.User LoggedInUser { get; private set; }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            string fullName = txtFullName.Text;
            string phone = txtPhone.Text;
            string email = txtEmail.Text;
            string username = txtUser.Text;
            string password = pwdPass.Password;

            if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(phone) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng điền các thông tin bắt buộc (Họ tên, SĐT, Mật khẩu).");
                return;
            }

            var newCustomer = new Customer
            {
                FullName = fullName,
                PhoneNumber = phone,
                Email = email,
                Username = string.IsNullOrEmpty(username) ? null : username,
                Points = 0,
                MembershipLevel = "Mới", // Set default level
                CreatedAt = DateTime.Now
            };

            if (_authService.RegisterCustomer(newCustomer, password))
            {
                // Auto-login logic
                var loginIdentity = !string.IsNullOrEmpty(username) ? username : phone;
                var userObj = _authService.Login(loginIdentity, password, "Customer");
                
                if (userObj is DAL.Entities.User user)
                {
                    LoggedInUser = user;
                    MessageBox.Show("Đăng ký thành công! Đang đăng nhập vào hệ thống...", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Đăng ký thành công! Vui lòng đăng nhập lại.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.Close();
                }
            }
            else
            {
                MessageBox.Show("Đăng ký thất bại. Số điện thoại hoặc Tên đăng nhập đã tồn tại.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
