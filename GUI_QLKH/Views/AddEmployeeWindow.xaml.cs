using DAL.Entities;
using System.Windows;
using System.Windows.Controls;

namespace GUI_QLKH.Views
{
    public partial class AddEmployeeWindow : Window
    {
        public User NewUser { get; private set; }
        public string Password => txtPassword.Password;
        private User _editUser;

        public AddEmployeeWindow(User userToEdit = null)
        {
            InitializeComponent();
            
            if (userToEdit != null)
            {
                _editUser = userToEdit;
                NewUser = userToEdit;
                lblTitle.Text = "Cập nhật nhân viên";
                
                txtFullname.Text = userToEdit.FullName;
                txtUsername.Text = userToEdit.Username;
                txtUsername.IsEnabled = false; // Prevent changing username
                txtPassword.Visibility = Visibility.Collapsed; // Hide password on edit for simplicity (or make specialized pass change)
                
                foreach(ComboBoxItem item in cboRole.Items)
                {
                    if (item.Content.ToString() == userToEdit.Role)
                    {
                        item.IsSelected = true;
                        break;
                    }
                }
            }
            else
            {
                NewUser = new User();
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullname.Text) || string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (_editUser == null && string.IsNullOrWhiteSpace(txtPassword.Password))
            {
                 MessageBox.Show("Vui lòng nhập mật khẩu!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                 return;
            }

            if (_editUser != null)
            {
                _editUser.FullName = txtFullname.Text;
                _editUser.Role = (cboRole.SelectedItem as ComboBoxItem)?.Content.ToString();
            }
            else
            {
                NewUser.FullName = txtFullname.Text;
                NewUser.Username = txtUsername.Text;
                NewUser.Role = (cboRole.SelectedItem as ComboBoxItem)?.Content.ToString();
            }

            DialogResult = true;
        }
    }
}
