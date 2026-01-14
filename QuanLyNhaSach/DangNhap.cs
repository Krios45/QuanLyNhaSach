using BUS_Bookstore;
using DTO_Bookstore;
using GUI_Bookstore;

namespace QuanLyNhaSach
{
    public partial class DangNhap : Form
    {
        TaiKhoan taikhoan = new TaiKhoan();
        TaiKhoanBUS TaiKhoanBUS = new TaiKhoanBUS();
        public DangNhap()
        {
            InitializeComponent();
        }

        private void but_DN_Dangnhap_Click(object sender, EventArgs e)
        {
            taikhoan.sTaiKhoan = txb_DN_Taikhoan.Text;
            taikhoan.sMatKhau = txb_DN_Matkhau.Text;

            string getUser = TaiKhoanBUS.CheckLogin(taikhoan);

            switch (getUser)
            {
                case "required_taikhoan":
                    MessageBox.Show("Vui lòng nhập tài khoản!");
                    return;
                case "required_matkhau":
                    MessageBox.Show("Vui lòng nhập mật khẩu!");
                    return;
                case "Tài khoản hoặc mật khẩu không đúng!":
                    MessageBox.Show("Tài khoản hoặc mật khẩu không đúng!");
                    return;
            }

            MessageBox.Show("Đăng nhập thành công!");

            // Prefer role id from DB
            var roleId = TaiKhoanBUS.GetRole(taikhoan.sTaiKhoan);
            Form nextForm;

            if (roleId == 1)                    // Admin
                nextForm = new QuanLy();
            else if (roleId == 2)               // User
                nextForm = new GUI_Bookstore.User();
            else if (string.Equals(getUser?.Trim(), "admin", StringComparison.OrdinalIgnoreCase))
                nextForm = new QuanLy();
            else if (string.Equals(getUser?.Trim(), "user", StringComparison.OrdinalIgnoreCase))
                nextForm = new GUI_Bookstore.User();
            else
                nextForm = new QuanLy();        // fallback

            this.Hide();
            nextForm.FormClosed += (s, args) => this.Close();
            nextForm.Show();
        }

        private void but_DN_Thoat_Click(object sender, EventArgs e)
        {
            var res = MessageBox.Show("Bạn có chắc muốn thoát khôn?", "Xác nhận", MessageBoxButtons.YesNo);
            if (res == DialogResult.Yes) Application.Exit();
            else if (res == DialogResult.No) this.Show();
        }

        private void txb_DN_Matkhau_TextChanged(object sender, EventArgs e) { }
    }
}
