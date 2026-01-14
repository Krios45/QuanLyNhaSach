using System.Data;
using DTO_Bookstore;
using DAL_Bookstore;

namespace BUS_Bookstore
{
    public class SachBus
    {
        public static DataTable LoadAllSach() => SachContext.GetAllSach();
        public static void AddSach(Sach sach) => SachContext.InsertSach(sach);
        public static bool DeleteSachByTenSach(string tenSach) => SachContext.DeleteSachByTenSach(tenSach);
        public static DataTable SearchSachByTen(string keyword) => SachContext.SearchSachByTen(keyword);
        public static bool UpdateSachByTen(Sach sach) => SachContext.UpdateSachByTen(sach);
    }
}
