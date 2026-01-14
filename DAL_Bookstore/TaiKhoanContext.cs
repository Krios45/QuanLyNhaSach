using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO_Bookstore;
using Microsoft.Data.SqlClient;
using System.Data;

namespace DAL_Bookstore
{
    public class TaiKhoanContext: DBContext
    {
        public string CheckLogin(TaiKhoan taikhoan)
        {
            string info = CheckLogicDTO(taikhoan);
            return info;
        }

        // 1 = Admin, 2 = User
        public int? GetRoleByUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username)) return null;

            using var conn = SqlConnectionData.Connect();
            using var cmd = new SqlCommand(
                "SELECT TOP (1) FK_iMaQuyen FROM dbo.tbl_TaiKhoan WHERE sTaiKhoan = @user", conn);
            cmd.Parameters.AddWithValue("@user", username.Trim());

            conn.Open();
            var result = cmd.ExecuteScalar();
            if (result == null || result == DBNull.Value) return null;
            if (int.TryParse(result.ToString(), out var role)) return role;
            return null;
        }
    }
}
