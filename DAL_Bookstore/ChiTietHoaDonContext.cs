using System;
using System.Data;
using Microsoft.Data.SqlClient;
using DTO_Bookstore;

namespace DAL_Bookstore
{
    public static class ChiTietHoaDonContext
    {
        public static void InsertChiTiet(ChiTietHoaDon ct)
        {
            if (ct == null) throw new ArgumentNullException(nameof(ct));
            if (ct.MaHoaDon <= 0) throw new ArgumentException("MaHoaDon invalid.", nameof(ct));
            if (string.IsNullOrWhiteSpace(ct.TenSach)) throw new ArgumentException("TenSach required.", nameof(ct));
            if (ct.SoLuong <= 0) throw new ArgumentException("SoLuong must be > 0.", nameof(ct));
            if (ct.Gia < 0) throw new ArgumentException("Gia must be >= 0.", nameof(ct));

            using var conn = SqlConnectionData.Connect();
            using var cmd = new SqlCommand(@"
                INSERT INTO dbo.ChiTietHoaDon(MaHoaDon, TenSach, SoLuong, Gia)
                VALUES(@MaHoaDon, @TenSach, @SoLuong, @Gia)", conn);

            cmd.Parameters.AddWithValue("@MaHoaDon", ct.MaHoaDon);
            cmd.Parameters.AddWithValue("@TenSach", ct.TenSach.Trim());
            cmd.Parameters.AddWithValue("@SoLuong", ct.SoLuong);
            cmd.Parameters.AddWithValue("@Gia", ct.Gia);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public static DataTable LoadByHoaDon(int maHoaDon)
        {
            using var conn = SqlConnectionData.Connect();
            using var cmd = new SqlCommand(@"
                SELECT TenSach, SoLuong, Gia, (Gia * SoLuong) AS ThanhTien
                FROM dbo.ChiTietHoaDon
                WHERE MaHoaDon = @MaHoaDon", conn);
            cmd.Parameters.AddWithValue("@MaHoaDon", maHoaDon);
            var dt = new DataTable();
            using var ad = new SqlDataAdapter(cmd);
            ad.Fill(dt);
            return dt;
        }

        // NEW: load all details across invoices (includes NgayLap)
        public static DataTable LoadAll()
        {
            using var conn = SqlConnectionData.Connect();
            using var cmd = new SqlCommand(@"
                SELECT  ct.MaHoaDon,
                        h.NgayLap,
                        ct.TenSach,
                        ct.SoLuong,
                        ct.Gia,
                        (ct.Gia * ct.SoLuong) AS ThanhTien
                FROM dbo.ChiTietHoaDon ct
                LEFT JOIN dbo.HoaDon h ON h.MaHoaDon = ct.MaHoaDon
                ORDER BY ct.MaHoaDon DESC, ct.TenSach;", conn);
            var dt = new DataTable();
            using var ad = new SqlDataAdapter(cmd);
            ad.Fill(dt);
            return dt;
        }

        // Delete detail by composite key (MaHoaDon + TenSach). Prefer a surrogate Id if your table has one.
        public static bool DeleteChiTiet(int maHoaDon, string tenSach)
        {
            if (maHoaDon <= 0) throw new ArgumentException("MaHoaDon invalid.", nameof(maHoaDon));
            if (string.IsNullOrWhiteSpace(tenSach)) throw new ArgumentException("TenSach required.", nameof(tenSach));

            using var conn = SqlConnectionData.Connect();
            using var cmd = new SqlCommand(@"
                DELETE FROM dbo.ChiTietHoaDon
                WHERE MaHoaDon = @MaHoaDon AND LTRIM(RTRIM(TenSach)) = LTRIM(RTRIM(@TenSach));
                SELECT @@ROWCOUNT;", conn);

            cmd.Parameters.AddWithValue("@MaHoaDon", maHoaDon);
            cmd.Parameters.AddWithValue("@TenSach", tenSach.Trim());

            conn.Open();
            var rows = Convert.ToInt32(cmd.ExecuteScalar() ?? 0);
            return rows > 0;
        }
    }
}