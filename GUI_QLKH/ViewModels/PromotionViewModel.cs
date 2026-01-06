using BLL.Services;
using DAL.Entities;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace GUI_QLKH.ViewModels
{
    public class PromotionViewModel : BaseViewModel
    {
        private readonly PromotionService _promotionService;

        public ObservableCollection<Promotion> Promotions { get; set; }

        private Promotion _selectedPromotion;
        public Promotion SelectedPromotion
        {
            get => _selectedPromotion;
            set { _selectedPromotion = value; OnPropertyChanged(); }
        }

        public ICommand AddCommand { get; set; }
        public ICommand EditCommand { get; set; }
        public ICommand DeleteCommand { get; set; }

        public PromotionViewModel()
        {
            _promotionService = new PromotionService();
            Promotions = new ObservableCollection<Promotion>();

            AddCommand = new RelayCommand(ExecuteAdd);
            EditCommand = new RelayCommand(ExecuteEdit, CanExecuteEdit);
            DeleteCommand = new RelayCommand(ExecuteDelete, CanExecuteEdit);

            LoadData();
        }

        private void LoadData()
        {
            Promotions.Clear();
            var list = _promotionService.GetAllPromotions();
            foreach (var item in list) Promotions.Add(item);
        }

        private void ExecuteAdd(object obj)
        {
            var win = new GUI_QLKH.Views.AddPromotionWindow();
            if (win.ShowDialog() == true)
            {
                _promotionService.AddPromotion(win.NewPromotion);
                LoadData();
            }
        }

        private bool CanExecuteEdit(object obj) => SelectedPromotion != null;

        private void ExecuteEdit(object obj)
        {
            if (SelectedPromotion == null) return;

            var win = new GUI_QLKH.Views.AddPromotionWindow(SelectedPromotion);
            if (win.ShowDialog() == true)
            {
                _promotionService.UpdatePromotion(SelectedPromotion);
                LoadData();
            }
        }

        private void ExecuteDelete(object obj)
        {
            if (SelectedPromotion == null) return;

            var result = MessageBox.Show($"Bạn có chắc muốn xóa khuyến mãi '{SelectedPromotion.Code}'?", 
                "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            
            if (result == MessageBoxResult.Yes)
            {
                _promotionService.DeletePromotion(SelectedPromotion.Id);
                LoadData();
            }
        }
    }
}
