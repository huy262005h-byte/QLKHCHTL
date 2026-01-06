using BLL.Services;
using LiveCharts;
using LiveCharts.Wpf;
using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace GUI_QLKH.ViewModels
{
    public class CashflowViewModel : BaseViewModel
    {
        private readonly CashflowService _cashflowService;

        private decimal _todayRevenue;
        public decimal TodayRevenue
        {
            get => _todayRevenue;
            set { _todayRevenue = value; OnPropertyChanged(); }
        }

        public SeriesCollection RevenueSeries { get; set; }
        public ObservableCollection<string> Labels { get; set; }
        public Func<double, string> YFormatter { get; set; }

        public CashflowViewModel()
        {
            _cashflowService = new CashflowService();
            RevenueSeries = new SeriesCollection();
            Labels = new ObservableCollection<string>();
            YFormatter = value => value.ToString("N0") + "đ";

            LoadData();
        }

        private void LoadData()
        {
            TodayRevenue = _cashflowService.GetTodayRevenue();

            var revenueData = _cashflowService.GetRevenueLast7Days();
            var labels = _cashflowService.GetLast7DaysLabels();

            RevenueSeries.Add(new LineSeries
            {
                Title = "Doanh thu",
                Values = new ChartValues<decimal>(revenueData),
                PointGeometry = DefaultGeometries.Circle,
                PointGeometrySize = 10
            });

            Labels.Clear();
            foreach (var l in labels) Labels.Add(l);
        }
    }
}
