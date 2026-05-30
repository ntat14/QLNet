using QLNet.Commands;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using QLNet;
using QLNet.Models;

namespace QLNet.ViewModels
{
    public class DashboardViewModel : BaseViewModel
    {
        private long _totalRevenue = 5420000; // Tiền kđ
        private long _fbRevenue = 1580000;
        private double _activeHours = 345.5;
        private int _totalBillCount = 132;
        private string _sqlServerStatus = "Connected (LocalDB\\MSSQLLocalDB)";
        private string _databaseName = "CyberNetDb";

        public long TotalRevenue
        {
            get => _totalRevenue;
            set => SetProperty(ref _totalRevenue, value);
        }

        public long FbRevenue
        {
            get => _fbRevenue;
            set => SetProperty(ref _fbRevenue, value);
        }

        public double ActiveHours
        {
            get => _activeHours;
            set => SetProperty(ref _activeHours, value);
        }

        public int TotalBillCount
        {
            get => _totalBillCount;
            set => SetProperty(ref _totalBillCount, value);
        }

        public string SqlServerStatus
        {
            get => _sqlServerStatus;
            set => SetProperty(ref _sqlServerStatus, value);
        }

        public string DatabaseName
        {
            get => _databaseName;
            set => SetProperty(ref _databaseName, value);
        }

        // Commands
        public ICommand BackupDatabaseCmd { get; }
        public ICommand RefreshStatsCmd { get; }

        public DashboardViewModel()
        {
            BackupDatabaseCmd = new RelayCommand(ExecuteBackupDatabase);
            RefreshStatsCmd = new RelayCommand(ExecuteRefreshStats);
        }

        private void ExecuteBackupDatabase(object? parameter)
        {
            try
            {
                // Giả lập xuất file backup SQL Server script .bak
                string folder = Path.Combine(AppDomain.DomainContext?.BaseDirectory ?? Environment.CurrentDirectory, "Backups");
                if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

                string fileName = $"CyberNetDb_Backup_{DateTime.Now:yyyyMMdd_HHmmss}.bak";
                string fullPath = Path.Combine(folder, fileName);

                File.WriteAllText(fullPath, "/* Simulated SQL Server Full Backup Binary Header */");

                MessageBox.Show($"Sao lưu cơ sở dữ liệu kết toán thành công!\nFile lưu tại: {fullPath}",
                    "Backup SQL Server", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi sao lưu: {ex.Message}", "Lỗi Hệ Thống", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ExecuteRefreshStats(object? parameter)
        {
            // Cập nhật ngẫu nhiên số giả định
            var rand = new Random();
            TotalRevenue += rand.Next(10000, 50000);
            FbRevenue += rand.Next(5000, 20000);
            TotalBillCount += 1;
            ActiveHours += 1.5;
        }
    }
}
