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
    public class MainViewModel : BaseViewModel
    {
        private BaseViewModel? _currentView;
        private string _activeTab = "dashboard";
        private string _username = "";
        private string _password = "";
        private string _loginErrorMessage = "";
        private bool _isLoggedIn;

        // Mô phỏng tài khoản ca trực hiện hành
        private string _currentStaffName = "";
        private string _currentStaffRole = "";

        // Danh sách thông báo dạng thanh trạng thái (Server logs)
        public ObservableCollection<string> ServerLogEntries { get; } = new();

        public BaseViewModel? CurrentView
        {
            get => _currentView;
            set => SetProperty(ref _currentView, value);
        }

        public string ActiveTab
        {
            get => _activeTab;
            set => SetProperty(ref _activeTab, value);
        }

        public string Username
        {
            get => _username;
            set => SetProperty(ref _username, value);
        }

        public string Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }

        public string LoginErrorMessage
        {
            get => _loginErrorMessage;
            set => SetProperty(ref _loginErrorMessage, value);
        }

        public bool IsLoggedIn
        {
            get => _isLoggedIn;
            set => SetProperty(ref _isLoggedIn, value);
        }

        public string CurrentStaffName
        {
            get => _currentStaffName;
            set => SetProperty(ref _currentStaffName, value);
        }

        public string CurrentStaffRole
        {
            get => _currentStaffRole;
            set => SetProperty(ref _currentStaffRole, value);
        }

        // Commands
        public ICommand LoginCmd { get; }
        public ICommand LogoutCmd { get; }
        public ICommand NavigateCmd { get; }

        public MainViewModel()
        {
            LoginCmd = new RelayCommand(ExecuteLogin);
            LogoutCmd = new RelayCommand(ExecuteLogout);
            NavigateCmd = new RelayCommand(ExecuteNavigate);

            // Trang ban đầu khi chạy ứng dụng
            IsLoggedIn = false;
            LogServerAction("Hệ thống QLNet khởi chế độ chờ xác thực...");
        }

        private void ExecuteLogin(object? parameter)
        {
            if (string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(Password))
            {
                LoginErrorMessage = "Hãy nhập đầy đủ thông tin tài khoản!";
                return;
            }

            // Kiểm tra tài khoản mô phỏng
            if (Username == "admin" && Password == "admin123")
            {
                CurrentStaffName = "Quản Trị Viên (Admin)";
                CurrentStaffRole = "QuanTri";
                IsLoggedIn = true;
                LoginErrorMessage = "";
                LogServerAction($"Tài khoản admin đã đăng nhập vào ca trực thành công.");
                NavigateToPage("dashboard");
            }
            else if (Username == "nhanvien" && Password == "nv123")
            {
                CurrentStaffName = "Nhân Viên Trực Ca";
                CurrentStaffRole = "NhanVien";
                IsLoggedIn = true;
                LoginErrorMessage = "";
                LogServerAction($"Nhân viên [nhanvien] đã mở ca trực.");
                NavigateToPage("dashboard");
            }
            else
            {
                LoginErrorMessage = "Tài khoản hoặc mật khẩu SQL Server không đúng!";
                LogServerAction($"Đăng nhập thất bại với tài khoản: {Username}");
            }
        }

        private void ExecuteLogout(object? parameter)
        {
            var result = MessageBox.Show("Xác nhận đăng xuất ca làm việc hiện tại?", "Hệ Thống Net", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                LogServerAction($"Đăng xuất tài khoản máy chủ: {CurrentStaffName}");
                IsLoggedIn = false;
                Username = "";
                Password = "";
                CurrentStaffName = "";
                CurrentStaffRole = "";
                CurrentView = null;
            }
        }

        private void ExecuteNavigate(object? parameter)
        {
            if (parameter is string tabName)
            {
                NavigateToPage(tabName);
            }
        }

        public void NavigateToPage(string pageName)
        {
            ActiveTab = pageName;
            switch (pageName)
            {
                case "dashboard":
                    CurrentView = new DashboardViewModel();
                    break;
                case "maytinh":
                    CurrentView = new MayTinhViewModel();
                    break;
                case "phiens":
                    CurrentView = new PhienViewModel();
                    break;
                case "khachhang":
                    CurrentView = new KhachHangViewModel();
                    break;
                case "dichvu":
                    CurrentView = new DichVuViewModel();
                    break;
                case "hoadon":
                    CurrentView = new HoaDonViewModel();
                    break;
                case "caidat":
                    CurrentView = new CaiDatViewModel();
                    break;
            }
            LogServerAction($"Điều hướng sang trang: {pageName.ToUpper()}");
        }

        public void LogServerAction(string action)
        {
            string timeStamp = DateTime.Now.ToString("HH:mm:ss");
            ServerLogEntries.Insert(0, $"[{timeStamp}] {action}");
        }
    }
}
