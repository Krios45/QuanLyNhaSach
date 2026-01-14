using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO_Bookstore;
using DAL_Bookstore;

namespace BUS_Bookstore
{
    public class TaiKhoanBUS
    {
        TaiKhoanContext tkContext = new TaiKhoanContext();
        public string CheckLogin(TaiKhoan taikhoan)
        {
            //Kiểm tra đăng nhập
            if (taikhoan.sTaiKhoan == "")
            {
                return "required_taikhoan";
            }
            if (taikhoan.sMatKhau == "")
            {
                return "required_matkhau";
            }
            string info = tkContext.CheckLogin(taikhoan);
            return info;
        }

        public int? GetRole(string username) => tkContext.GetRoleByUsername(username);
    }
}
