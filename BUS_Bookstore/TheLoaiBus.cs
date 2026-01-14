using System.Data;
using DAL_Bookstore;

namespace BUS_Bookstore
{
    public class TheLoaiBus
    {
        public static DataTable LoadAllTheLoai()
        {
            return TheLoaiContext.GetAllTheLoai();
        }

        public static int AddTheLoai(string tenTheLoai)
        {
            return TheLoaiContext.InsertTheLoai(tenTheLoai);
        }

        
        public static bool DeleteTheLoaiByTen(string tenTheLoai)
        {
            return TheLoaiContext.DeleteTheLoaiByTen(tenTheLoai);
        }
    }
}