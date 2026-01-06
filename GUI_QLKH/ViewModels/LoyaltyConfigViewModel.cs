using BLL.Services;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace GUI_QLKH.ViewModels
{
    public class LoyaltyConfigViewModel : BaseViewModel
    {
        private readonly ConfigService _configService;
        private LoyaltyConfig _config;

        private int _pointsPerUnit;
        public int PointsPerUnit
        {
            get => _pointsPerUnit;
            set { _pointsPerUnit = value; OnPropertyChanged(); }
        }

        public ObservableCollection<MembershipLevelConfig> Levels { get; set; }
        public MembershipLevelConfig SelectedLevel { get; set; }

        public ICommand SaveCommand { get; }
        public ICommand AddLevelCommand { get; }
        public ICommand RemoveLevelCommand { get; }
        public ICommand RefreshCommand { get; }

        public LoyaltyConfigViewModel()
        {
            _configService = new ConfigService();
            Levels = new ObservableCollection<MembershipLevelConfig>();

            SaveCommand = new RelayCommand(ExecuteSave);
            AddLevelCommand = new RelayCommand(ExecuteAddLevel);
            RemoveLevelCommand = new RelayCommand(ExecuteRemoveLevel);
            RefreshCommand = new RelayCommand(ExecuteRefresh);

            LoadConfig();
        }

        private void LoadConfig()
        {
            _config = _configService.GetConfig();
            PointsPerUnit = _config.PointsPerUnitCurrency;
            
            Levels.Clear();
            foreach (var l in _config.Levels)
            {
                Levels.Add(l);
            }
        }

        private void ExecuteRefresh(object obj)
        {
            LoadConfig();
        }

        private void ExecuteSave(object obj)
        {
            _config.PointsPerUnitCurrency = PointsPerUnit;
            _config.Levels = Levels.ToList();

            _configService.SaveConfig(_config);
            MessageBox.Show("Đã lưu cấu hình thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ExecuteAddLevel(object obj)
        {
            Levels.Add(new MembershipLevelConfig { Name = "New Level", MinPoints = 0 });
        }

        private void ExecuteRemoveLevel(object obj)
        {
            if (SelectedLevel != null)
            {
                Levels.Remove(SelectedLevel);
            }
            else
            {
                MessageBox.Show("Vui lòng chọn hạng cần xóa!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
