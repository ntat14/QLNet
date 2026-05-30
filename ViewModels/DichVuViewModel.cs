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
    public class DichVuViewModel : BaseViewModel
    {
        private ObservableCollection<DichVu> _dichVus = new ObservableCollection<DichVu>();
        private DichVu _selectedDV;

        // Các thuộc tính Form tương thích 100% cột CSDL
        private string _maDV = "";
        private string _tenDV = "";
        private string _trangThai = "ConHang";
        private decimal _donGia = 15000;

        public ObservableCollection<DichVu> DichVus
        {
            get => _dichVus;
            set => SetProperty(ref _dichVus, value);
        }

        public DichVu SelectedDV
        {
            get => _selectedDV;
            set
            {
                if (SetProperty(ref _selectedDV, value) && value != null)
                {
                    MaDV = value.MaDV;
                    TenDV = value.TenDV;
                    TrangThai = value.TrangThai;
                    DonGia = value.DonGia;
                }
            }
        }

        public string MaDV { get => _maDV; set => SetProperty(ref _maDV, value); }
        public string TenDV { get => _tenDV; set => SetProperty(ref _tenDV, value); }
        public string TrangThai { get => _trangThai; set => SetProperty(ref _trangThai, value); }
        public decimal DonGia { get => _donGia; set => SetProperty(ref _donGia, value); }

        // Commands
        public ICommand SaveDVCmd { get; }
        public ICommand RemoveDVCmd { get; }

        public DichVuViewModel()
        {
            SaveDVCmd = new RelayCommand(ExecuteSaveDV);
            RemoveDVCmd = new RelayCommand(ExecuteRemoveDV);
            LoadMenu();
        }

        private void LoadMenu()
        {
            DichVus = new ObservableCollection<DichVu>
            {
                new DichVu { MaDV = "DV01", TenDV = "Nước Tăng Lực Sting", TrangThai = "ConHang", DonGia = 15000 },
                new DichVu { MaDV = "DV02", TenDV = "Mì Gói Hảo Hảo trứng xào", TrangThai = "ConHang", DonGia = 20000 },
                new DichVu { MaDV = "DV03", TenDV = "Bánh Snack khoai tây", TrangThai = "ConHang", DonGia = 10000 },
                new DichVu { MaDV = "DV04", TenDV = "Cơm Chiên Dương Châu", TrangThai = "ConHang", DonGia = 35000 }
            };
        }

        private void ExecuteSaveDV(object parameter)
        {
            if (string.IsNullOrEmpty(MaDV) || string.IsNullOrEmpty(TenDV)) return;

            var existing = System.Linq.Enumerable.FirstOrDefault(DichVus, d => d.MaDV == MaDV);
            if (existing != null)
            {
                existing.TenDV = TenDV;
                existing.TrangThai = TrangThai;
                existing.DonGia = DonGia;
                MessageBox.Show("Thay đổi thông tin mặt hàng F&B thành công!");
            }
            else
            {
                DichVus.Add(new DichVu
                {
                    MaDV = MaDV,
                    TenDV = TenDV,
                    TrangThai = TrangThai,
                    DonGia = DonGia
                });
                MessageBox.Show("Thêm thực đơn và kho thành công!");
            }
            ResetForm();
        }

        private void ExecuteRemoveDV(object parameter)
        {
            if (SelectedDV == null) return;
            DichVus.Remove(SelectedDV);
            ResetForm();
        }

        private void ResetForm()
        {
            MaDV = "";
            TenDV = "";
            TrangThai = "ConHang";
            DonGia = 15000;
            SelectedDV = null;
        }
    }
}