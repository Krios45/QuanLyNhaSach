using System;
using System.Data;
using Microsoft.Data.SqlClient;
using DTO_Bookstore;

namespace DAL_Bookstore
{
    public static class HoaDonContext
    {
        public static int InsertHoaDon(HoaDon hd)
        {
            if (hd == null) throw new ArgumentNullException(nameof(hd));
            if (string.IsNullOrWhiteSpace(hd.TenKhachHang)) throw new ArgumentException("TenKhachHang is required.", nameof(hd));
            if (string.IsNullOrWhiteSpace(hd.SoDienThoai)) throw new ArgumentException("SoDienThoai is required.", nameof(hd));

            using var conn = SqlConnectionData.Connect();
            using var cmd = new SqlCommand(
                "INSERT INTO dbo.HoaDon(NgayLap, TenKhachHang, SoDienThoai) " +
                "OUTPUT INSERTED.MaHoaDon " +
                "VALUES(@NgayLap, @TenKhachHang, @SoDienThoai)", conn);

            cmd.Parameters.AddWithValue("@NgayLap", hd.NgayLap == default ? DateTime.UtcNow : hd.NgayLap);
            cmd.Parameters.AddWithValue("@TenKhachHang", hd.TenKhachHang.Trim());
            cmd.Parameters.AddWithValue("@SoDienThoai", hd.SoDienThoai.Trim());

            conn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public static DataTable GetAllHoaDon()
        {
            using var conn = SqlConnectionData.Connect();
            using var cmd = new SqlCommand(
                "SELECT MaHoaDon, NgayLap, TenKhachHang, SoDienThoai " +
                "FROM dbo.HoaDon ORDER BY MaHoaDon DESC", conn);
            using var adapter = new SqlDataAdapter(cmd);
            var dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }

        public static DataTable GetAllKhachHang()
        {
            using var conn = SqlConnectionData.Connect();
            using var cmd = new SqlCommand(@"
                SELECT DISTINCT
                       RTRIM(LTRIM(TenKhachHang)) AS TenKhachHang,
                       RTRIM(LTRIM(SoDienThoai))  AS SoDienThoai
                FROM dbo.HoaDon
                WHERE NULLIF(LTRIM(RTRIM(TenKhachHang)), '') IS NOT NULL
                  AND NULLIF(LTRIM(RTRIM(SoDienThoai)), '')  IS NOT NULL
                ORDER BY TenKhachHang;", conn);
            using var adapter = new SqlDataAdapter(cmd);
            var dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }

        public static bool DeleteHoaDonById(int maHoaDon)
        {
            using var conn = SqlConnectionData.Connect();
            using var cmd = new SqlCommand("DELETE FROM dbo.HoaDon WHERE MaHoaDon = @MaHoaDon; SELECT @@ROWCOUNT;", conn);
            cmd.Parameters.AddWithValue("@MaHoaDon", maHoaDon);
            conn.Open();
            var rows = Convert.ToInt32(cmd.ExecuteScalar() ?? 0);
            return rows > 0;
        }
    }
}