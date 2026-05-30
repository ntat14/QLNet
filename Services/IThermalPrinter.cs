using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QLNet;
using QLNet.Models;


namespace QLNet.Services
{
    public interface IThermalPrinter
    {
        /// <summary>
        /// Gửi lệnh in hóa đơn thanh toán trực tiếp ra máy in nhiệt (Ví dụ: Xprinter K80)
        /// </summary>
        /// <param name="invoice">Thông tin chung hóa đơn cần in</param>
        /// <param name="details">Danh mục dịch vụ gọi món chi tiết đi kèm</param>
        /// <returns>True nếu gửi in thành công, False nếu gặp sự cố</returns>
        Task<bool> PrintInvoiceAsync(object invoice, IEnumerable<object> details);

        /// <summary>
        /// Check trạng thái sẵn sàng của thiết bị kết nối máy in hóa đơn mặc định
        /// </summary>
        bool IsPrinterReady();
    }
}
