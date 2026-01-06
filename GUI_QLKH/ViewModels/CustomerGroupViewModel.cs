using BLL.Services;
using DAL.Entities;
using LiveCharts;
using LiveCharts.Wpf;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace GUI_QLKH.ViewModels
{
    public class CustomerGroupViewModel : BaseViewModel
    {
        private readonly CustomerService _customerService;

        public ObservableCollection<MembershipStat> MembershipStats { get; set; }
        public SeriesCollection ChartSeries { get; set; }
        public string[] Labels { get; set; }
        public System.Func<double, string> Formatter { get; set; }

        public ICommand RefreshCommand { get; }

        public CustomerGroupViewModel()
        {
            _customerService = new CustomerService();
            MembershipStats = new ObservableCollection<MembershipStat>();
            
            RefreshCommand = new RelayCommand(ExecuteRefresh);
            LoadData();
        }

        private void ExecuteRefresh(object obj)
        {
            LoadData();
        }

        private void LoadData()
        {
            var customers = _customerService.GetAllCustomers();
            var groups = customers.GroupBy(c => c.MembershipLevel ?? "Guest")
                                  .Select(g => new MembershipStat 
                                  { 
                                      LevelName = g.Key, 
                                      Count = g.Count(),
                                      TotalPoints = g.Sum(c => c.Points)
                                  })
                                  .OrderByDescending(x => x.Count)
                                  .ToList();

            MembershipStats.Clear();
            ChartSeries = new SeriesCollection();
            
            foreach (var g in groups)
            {
                MembershipStats.Add(g);
                ChartSeries.Add(new PieSeries
                {
                    Title = g.LevelName,
                    Values = new ChartValues<int> { g.Count },
                    DataLabels = true
                });
            }

            OnPropertyChanged(nameof(ChartSeries));
        }
    }

    public class MembershipStat
    {
        public string LevelName { get; set; }
        public int Count { get; set; }
        public int TotalPoints { get; set; }
    }
}
