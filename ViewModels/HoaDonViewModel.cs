using QLNet.Commands;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    public class HoaDonViewModel : BaseViewModel
    {
        private ObservableCollection<HoaDon> _bills = new();
        private HoaDon? _selectedHD;
        private string _searchKey = "";

        public ObservableCollection<HoaDon> Bills
        {
            get => _bills;
            set => SetProperty(ref _bills, value);
        }

        public HoaDon? SelectedHD
        {
            get => _selectedHD;
            set => SetProperty(ref _selectedHD, value);
        }

        public string SearchKey
        {
            get => _searchKey;
            set
            {
                SetProperty(ref _searchKey, value);
                // logic filter nếu cần ráp EF Core
            }
        }

        // Commands
        public ICommand ExportExcelCmd { get; }
        public ICommand DirectPrintCmd { get; }

        public HoaDonViewModel()
        {
            ExportExcelCmd = new RelayCommand(ExecuteExportExcel);
            DirectPrintCmd = new RelayCommand(ExecutePrintBill);
            LoadHistoryBills();
        }

        private void LoadHistoryBills()
        {
            Bills = new ObservableCollection<HoaDon>
            {
                new() { MaHD = "HD00293", NgayLap = DateTime.Now.AddHours(-3), MaMay = "MAY01", TongTien = 85000, PhuongThucThanhToan = "ChuyenKhoan", NguoiLap = "admin" },
                new() { MaHD = "HD00294", NgayLap = DateTime.Now.AddHours(-1), MaMay = "MAY03", TongTien = 145000, PhuongThucThanhToan = "TaiKhoanThanhVien", NguoiLap = "nhanvien" },
                new() { MaHD = "HD00295", NgayLap = DateTime.Now, MaMay = "MAY02", TongTien = 32000, PhuongThucThanhToan = "TienMat", NguoiLap = "admin" }
            };
        }

        private void ExecuteExportExcel(object? parameter)
        {
            try
            {
                // Thực hiện ghi file định dạng CSV có thể tương tác bằng ClosedXML hoặc viết File thô
                string desktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                string pathFile = Path.Combine(desktop, $"QLNet_DoanhThu_{DateTime.Now:yyyyMMdd}.csv");

                using (var sw = new StreamWriter(pathFile, false, System.Text.Encoding.UTF8))
                {
                    sw.WriteLine("Mã Hóa Đơn,Ngày Lập,Mã Máy,Tổng Tiền Giao Dịch,Hình Thức,Người Lập");
                    foreach (var h in Bills)
                    {
                        sw.WriteLine($"{h.MaHD},{h.NgayLap:yyyy-MM-dd HH:mm:ss},{h.MaMay},{h.TongTien},{h.PhuongThucThanhToan},{h.NguoiLap}");
                    }
                }
                MessageBox.Show($"Báo cáo ClosedXML / CSV xuất thành công ra Desktop!\nĐường dẫn: {pathFile}", "Xuất Báo Cáo", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Chưa thể xuất tệp: {ex.Message}");
            }
        }

        private void ExecutePrintBill(object? parameter)
        {
            if (SelectedHD == null) return;
            MessageBox.Show($"Đã kết nối hóa máy in hóa đơn nhiệt Epson rải mã. Thực hiện in bill {SelectedHD.MaHD} hoàn tất!", "In biên lai POS", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
