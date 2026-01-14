using System;
using System.Configuration;
using Microsoft.Data.SqlClient;
using DTO_Bookstore;
using System.Data;

namespace DAL_Bookstore
{ 
    public class SqlConnectionData
    {
        // Đọc chuỗi kết nối từ App.config
        public static SqlConnection Connect()
        {
            // Ưu tiên name="BookstoreDb"
            var cs = ConfigurationManager.ConnectionStrings["BookstoreDb"]?.ConnectionString;
            if (string.IsNullOrWhiteSpace(cs))
                throw new InvalidOperationException("Connection string 'BookstoreDb' không được cấu hình trong App.config.");

            return new SqlConnection(cs);
        }
    }

    public class DBContext
    {
        public static string CheckLogicDTO(TaiKhoan taikhoan)
        {
            string user = null;
            using var conn = SqlConnectionData.Connect();
            conn.Open();
            using var command = new SqlCommand("proc_logic", conn) { CommandType = CommandType.StoredProcedure };
            command.Parameters.AddWithValue("@user", taikhoan.sTaiKhoan);
            command.Parameters.AddWithValue("@pass", taikhoan.sMatKhau);

            using var reader = command.ExecuteReader();
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    user = reader.GetString(0);
                    return user;
                }
            }
            else
            {
                return "Tài khoản hoặc mật khẩu không đúng!";
            }
            return user;
        }
    }
}
