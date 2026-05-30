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
    public class PhienViewModel : BaseViewModel
    {
        private ObservableCollection<MayTinh> _phongMay { get; set; } = new();
        private ObservableCollection<CartItem> _selectedSessionCart { get; set; } = new();
        private MayTinh? _focusMay;

        // Hoạt động tính tiền toán
        private double _playTimeInMinutes = 0;
        private long _playTimeFee = 0;
        private long _playServiceFee = 0;
        private long _subTotal = 0;
        private long _finalInvoiceTotal = 0;

        // Trạng thái cho chọn hội viên / Khách vãng
        private string _targetMemberCode = "";
        private string _targetMemberName = "Khách vãng lai";

        public ObservableCollection<MayTinh> PhongMay
        {
            get => _phongMay;
            set => SetProperty(ref _phongMay, value);
        }

        public ObservableCollection<CartItem> SelectedSessionCart
        {
            get => _selectedSessionCart;
            set => SetProperty(ref _selectedSessionCart, value);
        }

        public MayTinh? FocusMay
        {
            get => _focusMay;
            set
            {
                if (SetProperty(ref _focusMay, value) && value != null)
                {
                    OnStationSelected(value);
                }
            }
        }

        public double PlayTimeInMinutes { get => _playTimeInMinutes; set => SetProperty(ref _playTimeInMinutes, value); }
        public long PlayTimeFee { get => _playTimeFee; set => SetProperty(ref _playTimeFee, value); }
        public long PlayServiceFee { get => _playServiceFee; set => SetProperty(ref _playServiceFee, value); }
        public long SubTotal { get => _subTotal; set => SetProperty(ref _subTotal, value); }
        public long FinalInvoiceTotal { get => _finalInvoiceTotal; set => SetProperty(ref _finalInvoiceTotal, value); }
        public string TargetMemberCode { get => _targetMemberCode; set => SetProperty(ref _targetMemberCode, value); }
        public string TargetMemberName { get => _targetMemberName; set => SetProperty(ref _targetMemberName, value); }

        // Commands
        public ICommand StartSessionCmd { get; }
        public ICommand OrderDishCmd { get; }
        public ICommand CheckoutClientCmd { get; }

        public PhienViewModel()
        {
            StartSessionCmd = new RelayCommand(ExecuteStartSession);
            OrderDishCmd = new RelayCommand(ExecuteOrderDish);
            CheckoutClientCmd = new RelayCommand(ExecuteCheckoutClient);

            LoadStations();
        }

        private void LoadStations()
        {
            PhongMay = new ObservableCollection<MayTinh>
            {
                new() { MaMay = "M01", TenMay = "Trạm 01 VIP", LoaiMay = "VIP", GiaGio = 8000, TrangThai = "Online" },
                new() { MaMay = "M02", TenMay = "Trạm 02 VIP", LoaiMay = "VIP", GiaGio = 8000, TrangThai = "SanSang" },
                new() { MaMay = "M03", TenMay = "Trạm 03 Arena", LoaiMay = "Arena", GiaGio = 12000, TrangThai = "Online" },
                new() { MaMay = "M04", TenMay = "Trạm 04 Thường", LoaiMay = "Thuong", GiaGio = 6000, TrangThai = "SanSang" }
            };
        }

        private void OnStationSelected(MayTinh station)
        {
            if (station.TrangThai == "Online")
            {
                // Giả lập phiên đang hoạt động được 1h30 phút
                PlayTimeInMinutes = 105; // 1h45p
                PlayTimeFee = (long)((PlayTimeInMinutes / 60.0) * station.GiaGio);
                TargetMemberName = "Nguyễn Văn Hội Viên";
                TargetMemberCode = "KH08332";

                // Món gọi kèm
                SelectedSessionCart = new ObservableCollection<CartItem>
                {
                    new() { TenDV = "Nước Tăng Lực Sting đỏ", SoLuong = 2, DonGia = 15000, ThanhTien = 30000 },
                    new() { TenDV = "Mì Tôm Trứng Xúc Xích", SoLuong = 1, DonGia = 25000, ThanhTien = 25000 }
                };

                CalculateTotals();
            }
            else
            {
                ResetInvoicePanel();
            }
        }

        private void CalculateTotals()
        {
            PlayServiceFee = SelectedSessionCart.Sum(i => i.ThanhTien);
            SubTotal = PlayTimeFee + PlayServiceFee;
            FinalInvoiceTotal = (long)(SubTotal * 1.1); // VAT 10%
        }

        private void ExecuteStartSession(object? parameter)
        {
            if (FocusMay == null) return;
            if (FocusMay.TrangThai == "Online")
            {
                MessageBox.Show("Máy đang trực tuyến không thể gửi yêu cầu bật lại!", "Mở máy", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            FocusMay.TrangThai = "Online";
            OnStationSelected(FocusMay);
            MessageBox.Show($"Kích hoạt quyền điều khiển mở máy {FocusMay.MaMay} thành công!", "Bật Máy Trạm", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ExecuteOrderDish(object? parameter)
        {
            if (FocusMay == null || FocusMay.TrangThai != "Online")
            {
                MessageBox.Show("Trạm máy phải trực tuyến để gọi món!", "Gọi dịch vụ F&B", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            SelectedSessionCart.Add(new CartItem { TenDV = "Coca-Cola Lon", SoLuong = 1, DonGia = 12000, ThanhTien = 12000 });
            CalculateTotals();
        }

        private void ExecuteCheckoutClient(object? parameter)
        {
            if (FocusMay == null || FocusMay.TrangThai != "Online") return;

            var r = MessageBox.Show($"Xác nhận lập hóa đơn & Đóng phiên của máy {FocusMay.MaMay}?\nTổng số tiền: {FinalInvoiceTotal:N0} VNĐ",
                "Kết toán hóa đơn", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (r == MessageBoxResult.Yes)
            {
                FocusMay.TrangThai = "SanSang";
                ResetInvoicePanel();
                MessageBox.Show("In hóa đơn kết toán hoàn tất. Trạm đã tắt và gán về trạng thái Sẵn sằng đón khách mới!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void ResetInvoicePanel()
        {
            PlayTimeInMinutes = 0;
            PlayTimeFee = 0;
            PlayServiceFee = 0;
            SubTotal = 0;
            FinalInvoiceTotal = 0;
            TargetMemberName = "Khách vãng lai";
            TargetMemberCode = "";
            SelectedSessionCart.Clear();
        }
    }

    // Helper Item
    public class CartItem
    {
        public string TenDV { get; set; } = "";
        public int SoLuong { get; set; }
        public long DonGia { get; set; }
        public long ThanhTien { get; set; }
    }
}
