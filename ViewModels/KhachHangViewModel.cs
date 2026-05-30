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
    public class KhachHangViewModel : BaseViewModel
    {
        private ObservableCollection<KhachHang> _khachHangs = new();
        private KhachHang? _selectedKH;
        private long _amountToTopup = 50000; // Số tiền nạp giả định

        public ObservableCollection<KhachHang> KhachHangs
        {
            get => _khachHangs;
            set => SetProperty(ref _khachHangs, value);
        }

        public KhachHang? SelectedKH
        {
            get => _selectedKH;
            set => SetProperty(ref _selectedKH, value);
        }

        public long AmountToTopup
        {
            get => _amountToTopup;
            set => SetProperty(ref _amountToTopup, value);
        }

        // Commands
        public ICommand TopUpCmd { get; }
        public ICommand CreateNewKHCmd { get; }

        public KhachHangViewModel()
        {
            TopUpCmd = new RelayCommand(ExecuteTopUp);
            CreateNewKHCmd = new RelayCommand(ExecuteCreateNewKH);
            LoadMembersInfo();
        }

        private void LoadMembersInfo()
        {
            KhachHangs = new ObservableCollection<KhachHang>
            {
                new() { MaKH = "KH001", HoTen = "Lê Hồng Quân", TenDangNhap = "hongquan99", SoDu = 120000, NgayTao = DateTime.Now.AddDays(-10) },
                new() { MaKH = "KH002", HoTen = "Trần Thanh Thảo", TenDangNhap = "thaotran", SoDu = 45000, NgayTao = DateTime.Now.AddDays(-5) },
                new() { MaKH = "KH003", HoTen = "Phạm Gia Bảo", TenDangNhap = "baobao_vip", SoDu = 450000, NgayTao = DateTime.Now.AddDays(-30) }
            };
        }

        private void ExecuteTopUp(object? parameter)
        {
            if (SelectedKH == null)
            {
                MessageBox.Show("Vui lòng chọn một Hội viên để nạp tiền!", "Nạp Tiền", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (AmountToTopup <= 1000)
            {
                MessageBox.Show("Số tiền nạp phải tối thiểu là 1,000đ", "Nạp Tiền", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            SelectedKH.SoDu += AmountToTopup;
            OnPropertyChanged(nameof(SelectedKH));
            MessageBox.Show($"Bạn đã nạp thành công {AmountToTopup:N0} đ vào ví hội viên: {SelectedKH.HoTen}!\nSố dư mới: {SelectedKH.SoDu:N0} đ",
                "Giao dịch ví thành công", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ExecuteCreateNewKH(object? parameter)
        {
            // Thiết lập hội viên mới nhanh
            var newKH = new KhachHang
            {
                MaKH = "KH" + (KhachHangs.Count + 1).ToString("D3"),
                HoTen = "Hội Viên Mới",
                TenDangNhap = "user_" + Guid.NewGuid().ToString().Substring(0, 5),
                SoDu = 20000,
                NgayTao = DateTime.Now
            };

            KhachHangs.Add(newKH);
            SelectedKH = newKH;
            MessageBox.Show("Hệ thống đã tự động gia tăng 1 Hội viên thử nghiệm mới vào Db!", "Tạo Tài Khoản", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
