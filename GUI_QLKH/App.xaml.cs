using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace GUI_QLKH
{
    public partial class App : Application
    {
        public static DAL.Entities.User CurrentUser { get; set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            
            // Seed demo data
            try
            {
                BLL.Services.DataSeeder.Seed();
            }
            catch (Exception ex)
            {
                // In production, log this. For now, silence or debug print
                MessageBox.Show("Lỗi khởi tạo dữ liệu (Seeding): " + ex.Message + "\n" + ex.StackTrace, "Lỗi Database", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            // Show Login Window AFTER seeding is complete
            var loginWindow = new Views.LoginWindow();
            loginWindow.Show();
        }
    }
}
