using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;

namespace BLL.Services
{
    public class LoyaltyConfig
    {
        public int PointsPerUnitCurrency { get; set; } = 10000; // 10,000 VND = 1 Point
        public List<MembershipLevelConfig> Levels { get; set; } = new List<MembershipLevelConfig>();

        public LoyaltyConfig()
        {
            // Defaults
            Levels.Add(new MembershipLevelConfig { Name = "Mới", MinPoints = 0 });
            Levels.Add(new MembershipLevelConfig { Name = "Thân thiết", MinPoints = 500 });
            Levels.Add(new MembershipLevelConfig { Name = "VIP", MinPoints = 1000 });
        }
    }

    public class MembershipLevelConfig
    {
        public string Name { get; set; }
        public int MinPoints { get; set; }
    }

    public class ConfigService
    {
        private readonly string _configPath;
        private LoyaltyConfig _currentConfig;

        public ConfigService()
        {
            _configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "loyalty_config.json");
            LoadConfig();
        }

        public LoyaltyConfig GetConfig()
        {
            return _currentConfig;
        }

        public void SaveConfig(LoyaltyConfig config)
        {
            _currentConfig = config;
            try 
            {
                string json = JsonConvert.SerializeObject(_currentConfig, Formatting.Indented);
                File.WriteAllText(_configPath, json);
            }
            catch(Exception) { /* Handle error? */ }
        }

        private void LoadConfig()
        {
            if (File.Exists(_configPath))
            {
                try
                {
                    string json = File.ReadAllText(_configPath);
                    _currentConfig = JsonConvert.DeserializeObject<LoyaltyConfig>(json);
                }
                catch
                {
                    _currentConfig = new LoyaltyConfig();
                }
            }
            else
            {
                _currentConfig = new LoyaltyConfig();
            }
        }
    }
}
