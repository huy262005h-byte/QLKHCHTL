using System;
using BLL.Services;
using System.Windows.Input;
using System.Windows;
using System.Windows.Controls;
using GUI_QLKH.Views;
using GUI_QLKH;

namespace GUI_QLKH.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly AuthService _authService;
        private string _username;
        private string _password;
        private bool _isPasswordVisible;
        private string _visiblePassword;
        private bool _isAdmin = true;
        private bool _isEmployee;
        private bool _isCustomer;

        public string Username
        {
            get => _username;
            set { _username = value; OnPropertyChanged(); }
        }

        public string Password
        {
            get => _password;
            set { _password = value; OnPropertyChanged(); }
        }

        public bool IsPasswordVisible
        {
            get => _isPasswordVisible;
            set { _isPasswordVisible = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsPasswordHidden)); }
        }

        public bool IsPasswordHidden => !IsPasswordVisible;

        public string VisiblePassword
        {
            get => _visiblePassword;
            set { _visiblePassword = value; OnPropertyChanged(); Password = value; }
        }

        public bool IsAdmin
        {
            get => _isAdmin;
            set { if (value) { _isAdmin = true; _isEmployee = _isCustomer = false; Role = "Admin"; UpdateUIState(); } }
        }

        public bool IsEmployee
        {
            get => _isEmployee;
            set { if (value) { _isEmployee = true; _isAdmin = _isCustomer = false; Role = "Employee"; UpdateUIState(); } }
        }

        public bool IsCustomer
        {
            get => _isCustomer;
            set { if (value) { _isCustomer = true; _isAdmin = _isEmployee = false; Role = "Customer"; UpdateUIState(); } }
        }

        private void UpdateUIState()
        {
            OnPropertyChanged(nameof(IsAdmin));
            OnPropertyChanged(nameof(IsEmployee));
            OnPropertyChanged(nameof(IsCustomer));
            OnPropertyChanged(nameof(UsernameHint));
            OnPropertyChanged(nameof(IsRegisterVisible));
        }

        public string UsernameHint => IsCustomer ? "Nhập số điện thoại/tên đăng nhập" : "Nhập tên đăng nhập";
        public bool IsRegisterVisible => IsCustomer;

        public string Role { get; set; } = "Admin";

        public ICommand LoginCommand { get; }
        public ICommand TogglePasswordCommand { get; }
        public ICommand ForgotPasswordCommand { get; }
        public ICommand RegisterCommand { get; }
        public ICommand GoogleLoginCommand { get; }

        public LoginViewModel()
        {
            _authService = new AuthService();
            LoginCommand = new RelayCommand(ExecuteLogin);
            TogglePasswordCommand = new RelayCommand(ExecuteTogglePassword);
            ForgotPasswordCommand = new RelayCommand(o => MessageBox.Show("Vui lòng nhập Số điện thoại hoặc Email để nhận mã xác nhận thay đổi mật khẩu.", "Quên mật khẩu"));
            RegisterCommand = new RelayCommand(o => {
                var regWin = new RegisterWindow();
                regWin.ShowDialog();

                // Check for auto-login
                if (regWin.LoggedInUser != null)
                {
                    App.CurrentUser = regWin.LoggedInUser;
                    var dashboard = new CustomerDashboardWindow();
                    dashboard.Show();
                    
                    // Close login window
                    if (o is Window loginWin)
                    {
                        loginWin.Close();
                    }
                    else
                    {
                        // Try to find it if not passed
                        foreach (Window w in Application.Current.Windows)
                        {
                            if (w is LoginWindow) { w.Close(); break; }
                        }
                    }
                }
            });
            GoogleLoginCommand = new RelayCommand(ExecuteGoogleLogin);
        }

        private async void ExecuteGoogleLogin(object parameter)
        {
            try
            {
                var googleService = new GoogleAuthService();
                // We show a message because it opens a browser
                MessageBox.Show("Ứng dụng sẽ mở trình duyệt để bạn đăng nhập tài khoản Google.", "Đăng nhập Google");
                
                string code = await googleService.InterceptCodeAsync();
                if (string.IsNullOrEmpty(code)) return;

                var googleUser = await googleService.GetUserInfoAsync(code);
                if (googleUser == null) return;

                var user = _authService.LoginWithGoogle(googleUser.Email, googleUser.Name);
                if (user != null)
                {
                    App.CurrentUser = user;
                    var dashboard = new CustomerDashboardWindow();
                    dashboard.Show();
                    if (parameter is Window win) win.Close();
                }
            }
            catch (Exception ex)
            {
                string msg = ex.Message;
                if (ex.InnerException != null) msg += "\nChi tiết: " + ex.InnerException.Message;
                MessageBox.Show("Lỗi đăng nhập Google: " + msg);
            }
        }

        private void ExecuteTogglePassword(object parameter)
        {
            if (parameter is PasswordBox pwdBox)
            {
                if (!IsPasswordVisible)
                {
                    VisiblePassword = pwdBox.Password;
                    IsPasswordVisible = true;
                }
                else
                {
                    pwdBox.Password = VisiblePassword;
                    IsPasswordVisible = false;
                }
            }
        }

        private void ExecuteLogin(object parameter)
        {
            if (parameter is Window currentWindow)
            {
                if (!IsPasswordVisible)
                {
                    var pwdBox = currentWindow.FindName("pwdBox") as PasswordBox;
                    if (pwdBox != null)
                    {
                        Password = pwdBox.Password;
                    }
                }
                else
                {
                    Password = VisiblePassword;
                }
            }

            if (string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(Password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin đăng nhập.");
                return;
            }

            var userObj = _authService.Login(Username, Password, Role);

            // EMERGENCY FAILSAFE: If Admin login fails with default credentials, attempt to self-heal
            if (userObj == null && Username.ToLower() == "admin" && Password == "123" && Role == "Admin")
            {
                bool rescueSuccess = _authService.RescueAdminAccount();
                if (rescueSuccess)
                {
                    userObj = _authService.Login(Username, Password, Role);
                    MessageBox.Show("Tài khoản Admin đã được khôi phục mặc định due to database reset.", "System Rescue");
                }
            }

            if (userObj != null)
            {
                // CRITICAL: Set CurrentUser BEFORE creating any new windows, 
                // because the new window's ViewModel (e.g. CustomerViewModel) 
                // might check App.CurrentUser in its constructor!
                App.CurrentUser = (DAL.Entities.User)userObj;

                Window nextWindow = null;
                string userRole = "";
                if (userObj is DAL.Entities.User u) userRole = u.Role;
                
                switch (userRole)
                {
                    case "Admin":
                        nextWindow = new MainWindow();
                        break;
                    case "Employee":
                        nextWindow = new EmployeePOSWindow();
                        break;
                    case "Customer":
                        nextWindow = new CustomerDashboardWindow();
                        break;
                }

                if (nextWindow != null)
                {
                    nextWindow.Show();
                    if (parameter is Window win)
                    {
                        win.Close();
                    }
                }
            }
            else
            {
                MessageBox.Show($"Đăng nhập thất bại. Vui lòng kiểm tra lại.\nUser: {Username}\nRole: {Role}", "Lỗi đăng nhập");
            }
        }
    }
}
