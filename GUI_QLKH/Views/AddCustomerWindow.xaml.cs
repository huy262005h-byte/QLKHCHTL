using DAL.Entities;
using System.Windows;
using System.Windows.Controls;

namespace GUI_QLKH.Views
{
    public partial class AddCustomerWindow : Window
    {
        public Customer NewCustomer { get; private set; }
        private Customer _editCustomer;

        public AddCustomerWindow(Customer customerToEdit = null)
        {
            InitializeComponent();
            
            if (customerToEdit != null)
            {
                _editCustomer = customerToEdit;
                NewCustomer = customerToEdit;
                lblTitle.Text = "Cập nhật khách hàng";
                
                txtFullname.Text = customerToEdit.FullName;
                txtPhone.Text = customerToEdit.PhoneNumber;
                txtEmail.Text = customerToEdit.Email;
                txtPoints.Text = customerToEdit.Points.ToString();
                
                foreach(ComboBoxItem item in cboLevel.Items)
                {
                    if (item.Content.ToString() == customerToEdit.MembershipLevel)
                    {
                        item.IsSelected = true;
                        break;
                    }
                }
            }
            else
            {
                NewCustomer = new Customer();
                cboLevel.SelectedIndex = 0;
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullname.Text) || string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Vui lòng nhập tên và số điện thoại!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!int.TryParse(txtPoints.Text, out int points)) points = 0;

            if (_editCustomer != null)
            {
                _editCustomer.FullName = txtFullname.Text;
                _editCustomer.PhoneNumber = txtPhone.Text;
                _editCustomer.Email = txtEmail.Text;
                _editCustomer.Points = points;
                _editCustomer.MembershipLevel = (cboLevel.SelectedItem as ComboBoxItem)?.Content.ToString();
            }
            else
            {
                NewCustomer.FullName = txtFullname.Text;
                NewCustomer.PhoneNumber = txtPhone.Text;
                NewCustomer.Email = txtEmail.Text;
                NewCustomer.Points = points;
                NewCustomer.MembershipLevel = (cboLevel.SelectedItem as ComboBoxItem)?.Content.ToString();
                NewCustomer.CreatedAt = System.DateTime.Now;
            }

            DialogResult = true;
        }
    }
}
