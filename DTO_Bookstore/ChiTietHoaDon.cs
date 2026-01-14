using System;

namespace DTO_Bookstore
{
    public class ChiTietHoaDon
    {
        public int MaHoaDon { get; set; }
        public string TenSach { get; set; } = "";
        public int SoLuong { get; set; }
        public decimal Gia { get; set; } // unit price
    }
}