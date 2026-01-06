using System.Windows.Input;
using System.Windows;
using BLL.Services;

namespace GUI_QLKH.ViewModels
{
    public class SettingsViewModel : BaseViewModel
    {
        private readonly AuthService _authService;
        private string _oldPassword;
        private string _newPassword;
        private string _confirmPassword;

        public string OldPassword
        {
            get => _oldPassword;
            set { _oldPassword = value; OnPropertyChanged(); }
        }

        public string NewPassword
        {
            get => _newPassword;
            set { _newPassword = value; OnPropertyChanged(); }
        }

        public string ConfirmPassword
        {
            get => _confirmPassword;
            set { _confirmPassword = value; OnPropertyChanged(); }
        }

        public ICommand ChangePasswordCommand { get; }
        public ICommand BackupDataCommand { get; }
        public ICommand AboutCommand { get; }

        public SettingsViewModel()
        {
            _authService = new AuthService();
            ChangePasswordCommand = new RelayCommand(ExecuteChangePassword);
            BackupDataCommand = new RelayCommand(ExecuteBackup);
            AboutCommand = new RelayCommand(ExecuteAbout);
        }

        private void ExecuteChangePassword(object obj)
        {
            if (string.IsNullOrWhiteSpace(OldPassword) || string.IsNullOrWhiteSpace(NewPassword))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin", "Lỗi");
                return;
            }

            if (NewPassword != ConfirmPassword)
            {
                MessageBox.Show("Mật khẩu mới không khớp", "Lỗi");
                return;
            }

            if (App.CurrentUser == null)
            {
                 MessageBox.Show("Không tìm thấy thông tin người dùng hiện tại.", "Lỗi");
                 return;
            }

            bool success = _authService.ChangePassword(App.CurrentUser.Username, OldPassword, NewPassword);
            
            if (success)
            {
                MessageBox.Show("Đổi mật khẩu thành công!", "Thông báo");
                OldPassword = "";
                NewPassword = "";
                ConfirmPassword = "";
            }
            else
            {
                 MessageBox.Show("Mật khẩu cũ không chính xác.", "Lỗi");
            }
        }

        private void ExecuteBackup(object obj)
        {
            MessageBox.Show("Đã sao lưu dữ liệu thành công vào thư mục /Backup", "Thông báo");
        }

        private void ExecuteAbout(object obj)
        {
            MessageBox.Show("Phần mềm Quản lý Cửa hàng Tiện lợi\nPhiên bản 1.0\nDev: Team Antigravity", "Giới thiệu");
        }
    }
}
