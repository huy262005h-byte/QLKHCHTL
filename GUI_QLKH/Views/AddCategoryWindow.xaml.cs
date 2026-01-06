using DAL.Entities;
using System.Windows;

namespace GUI_QLKH.Views
{
    public partial class AddCategoryWindow : Window
    {
        public string CategoryName => txtCategoryName.Text;

        public AddCategoryWindow()
        {
            InitializeComponent();
        }

        public AddCategoryWindow(Category category) : this()
        {
            txtCategoryName.Text = category.Name;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên danh mục!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            DialogResult = true;
        }
    }
}
