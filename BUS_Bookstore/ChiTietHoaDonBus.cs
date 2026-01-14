using System.Data;                   
using DAL_Bookstore;                 
using DTO_Bookstore;                 

namespace BUS_Bookstore
{
    
    public static class ChiTietHoaDonBus
    {
        // Thêm hóa đơn mới
        public static void AddChiTiet(ChiTietHoaDon ct) => ChiTietHoaDonContext.InsertChiTiet(ct);

        // Load danh sách theo mã
        public static DataTable LoadByHoaDon(int maHoaDon) => ChiTietHoaDonContext.LoadByHoaDon(maHoaDon);

        // Load all hóa đơn
        public static DataTable LoadAll() => ChiTietHoaDonContext.LoadAll();

        // Xóa hóa đơn
        public static bool DeleteChiTiet(int maHoaDon, string tenSach) => ChiTietHoaDonContext.DeleteChiTiet(maHoaDon, tenSach);
    }
}