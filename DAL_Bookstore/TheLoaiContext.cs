using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace DAL_Bookstore
{
    public class TheLoaiContext
    {
        public static DataTable GetAllTheLoai()
        {
            using var conn = SqlConnectionData.Connect();
            using var cmd = new SqlCommand("SELECT MaTheLoai, TenTheLoai FROM dbo.TheLoai", conn);
            using var adapter = new SqlDataAdapter(cmd);
            var dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }

        public static int InsertTheLoai(string tenTheLoai)
        {
            if (string.IsNullOrWhiteSpace(tenTheLoai))
                throw new ArgumentException("TenTheLoai is required.", nameof(tenTheLoai));

            using var conn = SqlConnectionData.Connect();
            using var cmd = new SqlCommand(
                "INSERT INTO dbo.TheLoai(TenTheLoai) VALUES(@TenTheLoai); SELECT CAST(SCOPE_IDENTITY() AS INT);",
                conn);
            cmd.Parameters.AddWithValue("@TenTheLoai", tenTheLoai.Trim());
            conn.Open();
            var newIdObj = cmd.ExecuteScalar();
            return Convert.ToInt32(newIdObj);
        }

        // UPDATED: Safely delete by name with FK check
        public static bool DeleteTheLoaiByTen(string tenTheLoai)
        {
            if (string.IsNullOrWhiteSpace(tenTheLoai))
                throw new ArgumentException("TenTheLoai is required.", nameof(tenTheLoai));

            using var conn = SqlConnectionData.Connect();
            using var cmd = new SqlCommand("dbo.sp_deleteTheLoaiByTen", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@TenTheLoai", tenTheLoai.Trim());
            conn.Open();
            var rows = Convert.ToInt32(cmd.ExecuteScalar() ?? 0);
            return rows > 0;
        }
    }
}