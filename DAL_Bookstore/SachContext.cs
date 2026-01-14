using System;
using System.Data;
using DTO_Bookstore;
using Microsoft.Data.SqlClient;

namespace DAL_Bookstore
{
    public class SachContext
    {
        // Lấy tất cả sách
        public static DataTable GetAllSach()
        {
            SqlConnection conn = SqlConnectionData.Connect();
            SqlCommand command = new SqlCommand("sp_allSach", conn) { CommandType = CommandType.StoredProcedure };
            SqlDataAdapter adapter = new SqlDataAdapter(command);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }

        // Thêm sách mới
        public static void InsertSach(Sach sach)
        {
            if (sach == null)
                throw new ArgumentNullException(nameof(sach));
            if (string.IsNullOrWhiteSpace(sach.TenSach))
                throw new ArgumentException("TenSach is required.", nameof(sach));
            if (string.IsNullOrWhiteSpace(sach.TacGia))
                throw new ArgumentException("TacGia is required.", nameof(sach));
            if (string.IsNullOrWhiteSpace(sach.Gia))
                throw new ArgumentException("Gia is required.", nameof(sach));
            if (sach.MaTheLoai <= 0)
                throw new ArgumentException("MaTheLoai must be a positive existing category id.", nameof(sach));

            using var conn = SqlConnectionData.Connect();
            conn.Open();

            using var tran = conn.BeginTransaction(IsolationLevel.ReadCommitted);
            try
            {
                using var command = new SqlCommand("sp_addSach", conn, tran)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue("@TenSach", sach.TenSach);
                command.Parameters.AddWithValue("@TacGia", sach.TacGia);
                command.Parameters.AddWithValue("@Gia", sach.Gia);
                command.Parameters.AddWithValue("@MaTheLoai", sach.MaTheLoai);
                command.Parameters.AddWithValue("@NhaXuatBan", (object?)sach.NhaXuatBan ?? DBNull.Value);
                command.Parameters.AddWithValue("@SoLuong", sach.SoLuong);

                command.ExecuteNonQuery();

                // Nếu cần các thao tác bổ sung liên quan (ví dụ ghi log, cập nhật bảng phụ),
                // thực hiện tại đây với cùng transaction.

                tran.Commit();
            }
            catch
            {
                // Rollback khi có lỗi
                try { tran.Rollback(); } catch { /* ignore rollback failures */ }
                throw;
            }
        }

        public static bool DeleteSachByTenSach(string tenSach)
        {
            if (string.IsNullOrWhiteSpace(tenSach))
                throw new ArgumentException("TenSach is required.", nameof(tenSach));

            using var conn = SqlConnectionData.Connect();
            using var cmd = new SqlCommand("sp_deleteSachByTenSach", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@TenSach", tenSach.Trim());

            conn.Open();
            var rows = Convert.ToInt32(cmd.ExecuteScalar() ?? 0);
            return rows > 0;
        }

        public static DataTable SearchSachByTen(string keyword)
        {
            using var conn = SqlConnectionData.Connect();
            using var cmd = new SqlCommand("sp_searchSachByTen", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@Keyword", string.IsNullOrWhiteSpace(keyword) ? (object)DBNull.Value : keyword.Trim());

            using var adapter = new SqlDataAdapter(cmd);
            var dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }

        public static bool UpdateSachByTen(Sach sach)
        {
            if (sach == null) throw new ArgumentNullException(nameof(sach));
            if (string.IsNullOrWhiteSpace(sach.TenSach)) throw new ArgumentException("TenSach is required.", nameof(sach));
            if (string.IsNullOrWhiteSpace(sach.TacGia)) throw new ArgumentException("TacGia is required.", nameof(sach));
            if (string.IsNullOrWhiteSpace(sach.Gia)) throw new ArgumentException("Gia is required.", nameof(sach));
            if (sach.MaTheLoai <= 0) throw new ArgumentException("MaTheLoai must be positive.", nameof(sach));

            using var conn = SqlConnectionData.Connect();
            conn.Open();

            using var tran = conn.BeginTransaction(IsolationLevel.ReadCommitted);
            try
            {
                using var cmd = new SqlCommand("sp_updateSachByTen", conn, tran) { CommandType = CommandType.StoredProcedure };

                cmd.Parameters.AddWithValue("@TenSach", sach.TenSach.Trim());
                cmd.Parameters.AddWithValue("@TacGia", sach.TacGia.Trim());
                cmd.Parameters.AddWithValue("@Gia", sach.Gia.Trim());
                cmd.Parameters.AddWithValue("@MaTheLoai", sach.MaTheLoai);
                cmd.Parameters.AddWithValue("@NhaXuatBan", (object?)sach.NhaXuatBan ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@SoLuong", sach.SoLuong);

                var rows = Convert.ToInt32(cmd.ExecuteScalar() ?? 0);
                tran.Commit();
                return rows > 0;
            }
            catch
            {
                try { tran.Rollback(); } catch { }
                throw;
            }
        }
    }
}
    