using QLNet.Commands;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using QLNet;
using QLNet.Models;
namespace QLNet.ViewModels
{
    public class MayTinhViewModel : BaseViewModel
    {
        private ObservableCollection<MayTinh> _mayTinhs = new();
        private MayTinh? _selectedMay;
        private string _searchKeyword = "";

        // Form properties
        private string _maMay = "";
        private string _tenMay = "";
        private string _loaiMay = "VIP";
        private int _giaGio = 8000;
        private string _khuVuc = "Tang1";

        public ObservableCollection<MayTinh> MayTinhs
        {
            get => _mayTinhs;
            set => SetProperty(ref _mayTinhs, value);
        }

        public MayTinh? SelectedMay
        {
            get => _selectedMay;
            set
            {
                if (SetProperty(ref _selectedMay, value) && value != null)
                {
                    MaMay = value.MaMay;
                    TenMay = value.TenMay;
                    LoaiMay = value.LoaiMay;
                    GiaGio = value.GiaGio;
                    KhuVuc = value.KhuVuc;
                }
            }
        }

        public string SearchKeyword
        {
            get => _searchKeyword;
            set
            {
                SetProperty(ref _searchKeyword, value);
                ExecuteSearch();
            }
        }

        public string MaMay { get => _maMay; set => SetProperty(ref _maMay, value); }
        public string TenMay { get => _tenMay; set => SetProperty(ref _tenMay, value); }
        public string LoaiMay { get => _loaiMay; set => SetProperty(ref _loaiMay, value); }
        public int GiaGio { get => _giaGio; set => SetProperty(ref _giaGio, value); }
        public string KhuVuc { get => _khuVuc; set => SetProperty(ref _khuVuc, value); }

        // Commands
        public ICommand SaveCmd { get; }
        public ICommand DeleteCmd { get; }
        public ICommand ForceOfflineCmd { get; }
        public ICommand LockComputerCmd { get; }

        public MayTinhViewModel()
        {
            SaveCmd = new RelayCommand(ExecuteSave);
            DeleteCmd = new RelayCommand(ExecuteDelete);
            ForceOfflineCmd = new RelayCommand(ExecuteForceOffline);
            LockComputerCmd = new RelayCommand(ExecuteLock);

            LoadComputersData();
        }

        private void LoadComputersData()
        {
            // Dữ liệu mẫu ban đầu mô phỏng cơ sở SQL Server
            MayTinhs = new ObservableCollection<MayTinh>
            {
                new() { MaMay = "MAY01", TenMay = "Trạm VIP 01", LoaiMay = "VIP", GiaGio = 8000, KhuVuc = "Tang1", TrangThai = "Online" },
                new() { MaMay = "MAY02", TenMay = "Trạm VIP 02", LoaiMay = "VIP", GiaGio = 8000, KhuVuc = "Tang1", TrangThai = "SanSang" },
                new() { MaMay = "MAY03", TenMay = "Trạm Thường 03", LoaiMay = "Thuong", GiaGio = 6000, KhuVuc = "Tang2", TrangThai = "SanSang" },
                new() { MaMay = "MAY04", TenMay = "Đấu trường Arena 04", LoaiMay = "Arena", GiaGio = 12000, KhuVuc = "KhuThiDau", TrangThai = "Khoa" }
            };
        }

        private void ExecuteSave(object? parameter)
        {
            if (string.IsNullOrEmpty(MaMay) || string.IsNullOrEmpty(TenMay))
            {
                MessageBox.Show("Mã máy và Tên máy không được để trống!", "Lỗi nhập liệu", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var baseComputer = MayTinhs.FirstOrDefault(m => m.MaMay == MaMay);
            if (baseComputer != null) // Cập nhật
            {
                baseComputer.TenMay = TenMay;
                baseComputer.LoaiMay = LoaiMay;
                baseComputer.GiaGio = GiaGio;
                baseComputer.KhuVuc = KhuVuc;
                MessageBox.Show("Cập nhật thông tin máy trạm thành hành!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else // Thêm mới
            {
                MayTinhs.Add(new MayTinh
                {
                    MaMay = MaMay,
                    TenMay = TenMay,
                    LoaiMay = LoaiMay,
                    GiaGio = GiaGio,
                    KhuVuc = KhuVuc,
                    TrangThai = "SanSang"
                });
                MessageBox.Show("Thêm mới trạm máy chơi thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            }

            // Xóa form trống
            ResetForm();
        }

        private void ExecuteDelete(object? parameter)
        {
            if (SelectedMay == null) return;
            var result = MessageBox.Show($"Xác nhận xóa máy trạm {SelectedMay.MaMay}?", "Xóa thiết bị", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                MayTinhs.Remove(SelectedMay);
                ResetForm();
            }
        }

        private void ExecuteForceOffline(object? parameter)
        {
            if (SelectedMay == null) return;
            SelectedMay.TrangThai = "SanSang";
            MessageBox.Show($"Đã gửi lệnh ngắt tiến trình tắt máy trạm {SelectedMay.MaMay} từ xa.", "Tắt Máy", MessageBoxButton.OK, MessageBoxImage.Information);
            OnPropertyChanged(nameof(SelectedMay));
        }

        private void ExecuteLock(object? parameter)
        {
            if (SelectedMay == null) return;
            SelectedMay.TrangThai = "Khoa";
            MessageBox.Show($"Máy {SelectedMay.MaMay} đã bị gán khóa (Lock Screen).", "Khóa máy", MessageBoxButton.OK, MessageBoxImage.Warning);
            OnPropertyChanged(nameof(SelectedMay));
        }

        private void ExecuteSearch()
        {
            // Thực hiện lọc dữ liệu nếu chạy thực tế
        }

        private void ResetForm()
        {
            MaMay = "";
            TenMay = "";
            LoaiMay = "VIP";
            GiaGio = 8000;
            KhuVuc = "Tang1";
            SelectedMay = null;
        }
    }
}
