using System;
using System.Data;
using System.Text;
using Microsoft.Data.SqlClient;

namespace DAL_Bookstore
{
    public static class ThongKeContext
    {
        public static DataTable GetChiTietHoaDonKemTheLoai()
        {
            using var conn = SqlConnectionData.Connect();

            var sql = new StringBuilder(@"
                                            SELECT  ct.MaHoaDon,
                                                    h.NgayLap,
                                                    ct.TenSach,
                                                    ct.SoLuong,
                                                    ct.Gia,
                                                    (ct.Gia * ct.SoLuong) AS ThanhTien,
                                                    tl.TenTheLoai
                                            FROM dbo.ChiTietHoaDon ct
                                            INNER JOIN dbo.HoaDon h ON h.MaHoaDon = ct.MaHoaDon
                                            INNER JOIN dbo.Sach s 
                                                ON LTRIM(RTRIM(s.TenSach)) COLLATE DATABASE_DEFAULT 
                                                 = LTRIM(RTRIM(ct.TenSach)) COLLATE DATABASE_DEFAULT
                                            INNER JOIN dbo.TheLoai tl ON tl.MaTheLoai = s.MaTheLoai
                                            ORDER BY ct.MaHoaDon DESC, ct.TenSach;");

            using var cmd = new SqlCommand(sql.ToString(), conn);
            using var ad = new SqlDataAdapter(cmd);
            var dt = new DataTable();
            ad.Fill(dt);
            return dt;
        }

        public static DataTable GetDoanhThuTheoTheLoai(DateTime? tuNgay = null, DateTime? denNgay = null)
        {
            using var conn = SqlConnectionData.Connect();

            var sql = new StringBuilder(@"
                                            SELECT  tl.MaTheLoai,
                                                    tl.TenTheLoai,
                                                    SUM(ct.Gia * ct.SoLuong) AS DoanhThu
                                            FROM dbo.ChiTietHoaDon ct
                                            INNER JOIN dbo.HoaDon h ON h.MaHoaDon = ct.MaHoaDon
                                            INNER JOIN dbo.Sach s 
                                                ON LTRIM(RTRIM(s.TenSach)) COLLATE DATABASE_DEFAULT 
                                                 = LTRIM(RTRIM(ct.TenSach)) COLLATE DATABASE_DEFAULT
                                            INNER JOIN dbo.TheLoai tl ON tl.MaTheLoai = s.MaTheLoai");

            bool hasCondition = tuNgay.HasValue || denNgay.HasValue;
            if (hasCondition) sql.Append(" WHERE ");

            bool added = false;
            if (tuNgay.HasValue)
            {
                sql.Append("h.NgayLap >= @TuNgay");
                added = true;
            }
            if (denNgay.HasValue)
            {
                if (added) sql.Append(" AND ");
                sql.Append("h.NgayLap < @DenNgayPlusOne");
            }

            sql.Append(@"
                            GROUP BY tl.MaTheLoai, tl.TenTheLoai
                            ORDER BY DoanhThu DESC;");

            using var cmd = new SqlCommand(sql.ToString(), conn);
            if (tuNgay.HasValue) cmd.Parameters.AddWithValue("@TuNgay", tuNgay.Value);
            if (denNgay.HasValue) cmd.Parameters.AddWithValue("@DenNgayPlusOne", denNgay.Value.Date.AddDays(1));

            using var ad = new SqlDataAdapter(cmd);
            var dt = new DataTable();
            ad.Fill(dt);
            return dt;
        }
    }
}