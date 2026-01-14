using System.Data;
using DTO_Bookstore;
using DAL_Bookstore;

namespace BUS_Bookstore
{
    public static class HoaDonBus
    {
        public static int TaoHoaDon(HoaDon hd) => HoaDonContext.InsertHoaDon(hd);
        public static DataTable LoadAllHoaDon() => HoaDonContext.GetAllHoaDon();
        public static DataTable LoadAllKhachHang() => HoaDonContext.GetAllKhachHang();
        public static bool XoaHoaDon(int maHoaDon) => HoaDonContext.DeleteHoaDonById(maHoaDon);
    }
}