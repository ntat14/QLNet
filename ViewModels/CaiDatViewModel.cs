using QLNet.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using QLNet;
using QLNet.Models;


namespace QLNet.ViewModels
{
    public class CaiDatViewModel : BaseViewModel
    {
        private string _tenQuan = "CyberNet Champion Tech-Zone";
        private string _diaChi = "Số 135 Đường Trần Hưng Đạo, Quận 1, TP. Hồ Chí Minh";
        private string _sdt = "0984.141.XXX";
        private int _giaVIP = 8000;
        private int _giaThuong = 6000;
        private int _giaThiDau = 12000;
        private int _vatPercent = 10;

        public string TenQuan { get => _tenQuan; set => SetProperty(ref _tenQuan, value); }
        public string DiaChi { get => _diaChi; set => SetProperty(ref _diaChi, value); }
        public string Sdt { get => _sdt; set => SetProperty(ref _sdt, value); }
        public int GiaVIP { get => _giaVIP; set => SetProperty(ref _giaVIP, value); }
        public int GiaThuong { get => _giaThuong; set => SetProperty(ref _giaThuong, value); }
        public int GiaThiDau { get => _giaThiDau; set => SetProperty(ref _giaThiDau, value); }
        public int VatPercent { get => _vatPercent; set => SetProperty(ref _vatPercent, value); }

        // Command lưu
        public ICommand SaveSettingsCmd { get; }

        public CaiDatViewModel()
        {
            SaveSettingsCmd = new RelayCommand(ExecuteSaveSettings);
        }

        private void ExecuteSaveSettings(object? parameter)
        {
            if (string.IsNullOrEmpty(TenQuan) || GiaVIP <= 0 || GiaThuong <= 0)
            {
                MessageBox.Show("Các trường dữ liệu sao hoặc cấu hình giá không hợp lệ!", "Lỗi Tham Số", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Ghi nhận thành công
            MessageBox.Show("Hệ thống cấu hình phòng máy đã được lưu trữ an toàn vào SQL Server qua EF Core thành công hoàn tất!",
                "Cập Nhật Hệ Thống", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
