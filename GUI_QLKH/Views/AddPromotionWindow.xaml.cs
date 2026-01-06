using DAL.Entities;
using System;
using System.Windows;
using System.Windows.Controls;

namespace GUI_QLKH.Views
{
    public partial class AddPromotionWindow : Window
    {
        public Promotion NewPromotion { get; private set; }
        private Promotion _editPromotion;

        public AddPromotionWindow(Promotion promoToEdit = null)
        {
            InitializeComponent();
            
            if (promoToEdit != null)
            {
                _editPromotion = promoToEdit;
                NewPromotion = promoToEdit;
                lblTitle.Text = "Cập nhật khuyến mãi";
                
                txtCode.Text = promoToEdit.Code;
                txtDesc.Text = promoToEdit.Description;
                txtPercent.Text = promoToEdit.DiscountPercentage.ToString();
                txtMaxAmount.Text = promoToEdit.MaxDiscountAmount.ToString();
                txtQuantity.Text = promoToEdit.Quantity.ToString();
                dpStart.SelectedDate = promoToEdit.StartDate;
                dpEnd.SelectedDate = promoToEdit.EndDate;
                chkActive.IsChecked = promoToEdit.IsActive;

                foreach(ComboBoxItem item in cboTarget.Items)
                {
                    if (item.Content.ToString() == promoToEdit.TargetMembershipLevel)
                    {
                        item.IsSelected = true;
                        break;
                    }
                }
            }
            else
            {
                NewPromotion = new Promotion();
                txtQuantity.Text = "100"; // Default
                dpStart.SelectedDate = DateTime.Now;
                dpEnd.SelectedDate = DateTime.Now.AddDays(7);
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCode.Text))
            {
                MessageBox.Show("Vui lòng nhập mã khuyến mãi!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            decimal percent = 0;
            decimal maxAmount = 0;
            int quantity = 0;
            decimal.TryParse(txtPercent.Text, out percent);
            decimal.TryParse(txtMaxAmount.Text, out maxAmount);
            int.TryParse(txtQuantity.Text, out quantity);

            if (_editPromotion != null)
            {
                _editPromotion.Code = txtCode.Text;
                _editPromotion.Description = txtDesc.Text;
                _editPromotion.DiscountPercentage = percent;
                _editPromotion.MaxDiscountAmount = maxAmount;
                _editPromotion.Quantity = quantity;
                _editPromotion.StartDate = dpStart.SelectedDate ?? DateTime.Now;
                _editPromotion.EndDate = dpEnd.SelectedDate ?? DateTime.Now;
                _editPromotion.IsActive = chkActive.IsChecked ?? false;
                _editPromotion.TargetMembershipLevel = (cboTarget.SelectedItem as ComboBoxItem)?.Content.ToString();
            }
            else
            {
                NewPromotion.Code = txtCode.Text;
                NewPromotion.Description = txtDesc.Text;
                NewPromotion.DiscountPercentage = percent;
                NewPromotion.MaxDiscountAmount = maxAmount;
                NewPromotion.Quantity = quantity;
                NewPromotion.StartDate = dpStart.SelectedDate ?? DateTime.Now;
                NewPromotion.EndDate = dpEnd.SelectedDate ?? DateTime.Now;
                NewPromotion.IsActive = chkActive.IsChecked ?? false;
                NewPromotion.TargetMembershipLevel = (cboTarget.SelectedItem as ComboBoxItem)?.Content.ToString();
            }

            DialogResult = true;
        }
    }
}
