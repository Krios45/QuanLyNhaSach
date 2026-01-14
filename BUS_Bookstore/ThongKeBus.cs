using System;
using System.Data;
using DAL_Bookstore;

namespace BUS_Bookstore
{
    public static class ThongKeBus
    {
        public static DataTable DoanhThuTheoTheLoai(DateTime? tuNgay = null, DateTime? denNgay = null)
            => ThongKeContext.GetDoanhThuTheoTheLoai(tuNgay, denNgay);

        // NEW: return all invoice details with category name
        public static DataTable ChiTietHoaDonKemTheLoai()
            => ThongKeContext.GetChiTietHoaDonKemTheLoai();
    }
}