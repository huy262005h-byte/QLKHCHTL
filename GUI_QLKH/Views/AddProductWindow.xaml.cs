using DAL.Entities;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace GUI_QLKH.Views
{
    public partial class AddProductWindow : Window
    {
        public Product NewProduct { get; private set; }
        private Product _editProduct;

        public AddProductWindow(List<Category> categories, Product productToEdit = null, string initialBarcode = null)
        {
            InitializeComponent();
            cboCategory.ItemsSource = categories;

            if (productToEdit != null)
            {
                _editProduct = productToEdit;
                NewProduct = productToEdit;
                lblTitle.Text = "Cập nhật sản phẩm";
                
                txtName.Text = productToEdit.Name;
                txtBarcode.Text = productToEdit.Barcode;
                txtPrice.Text = productToEdit.Price.ToString();
                txtStock.Text = productToEdit.StockQuantity.ToString();
                txtImage.Text = productToEdit.ImagePath;
                cboCategory.SelectedValue = productToEdit.CategoryId;
            }
            else
            {
                NewProduct = new Product();
                if (!string.IsNullOrEmpty(initialBarcode))
                {
                    txtBarcode.Text = initialBarcode;
                }
            }
        }

        private async void BtnLookup_Click(object sender, RoutedEventArgs e)
        {
            var barcode = txtBarcode.Text;
            if (string.IsNullOrWhiteSpace(barcode))
            {
                MessageBox.Show("Vui lòng nhập mã vạch trước khi tìm kiếm!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                Mouse.OverrideCursor = Cursors.Wait;
                var service = new BLL.Services.ProductLookupService();
                var info = await service.LookupBarcodeAsync(barcode);

                if (info.Found)
                {
                    txtName.Text = info.Name;
                    if (!string.IsNullOrEmpty(info.ImageUrl))
                    {
                        txtImage.Text = info.ImageUrl;
                    }
                    MessageBox.Show($"Đã tìm thấy: {info.Name}", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("Không tìm thấy thông tin sản phẩm này!", "Kết quả", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tra cứu: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                Mouse.OverrideCursor = null;
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtPrice.Text))
            {
                MessageBox.Show("Vui lòng nhập tên và giá sản phẩm!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price))
            {
                MessageBox.Show("Giá bán không hợp lệ!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            int stock = 0;
            int.TryParse(txtStock.Text, out stock);

            if (_editProduct != null)
            {
                // Updating bound object reference
                _editProduct.Name = txtName.Text;
                _editProduct.Barcode = txtBarcode.Text;
                _editProduct.CategoryId = (int?)cboCategory.SelectedValue;
                _editProduct.Price = price;
                _editProduct.StockQuantity = stock;
                _editProduct.ImagePath = txtImage.Text;
            }
            else
            {
                NewProduct.Name = txtName.Text;
                NewProduct.Barcode = txtBarcode.Text;
                NewProduct.CategoryId = (int?)cboCategory.SelectedValue;
                NewProduct.Price = price;
                NewProduct.StockQuantity = stock;
                NewProduct.ImagePath = txtImage.Text;
                NewProduct.CreatedAt = DateTime.Now;
            }

            DialogResult = true;
        }
    }
}
