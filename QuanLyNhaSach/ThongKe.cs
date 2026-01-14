using System;
using System.Data;
using System.Windows.Forms;
using BUS_Bookstore;

namespace GUI_Bookstore
{
    public partial class ThongKe : Form
    {
        public ThongKe()
        {
            InitializeComponent();
            this.Load += ThongKe_Load;
        }

        private void ThongKe_Load(object? sender, EventArgs e)
        {
            try
            {
                dgv_ThongKe.AutoGenerateColumns = true;
                // Hiển thị toàn bộ chi tiết hóa đơn kèm thể loại
                dgv_ThongKe.DataSource = ThongKeBus.ChiTietHoaDonKemTheLoai();
                dgv_ThongKe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgv_ThongKe.ReadOnly = true;
                dgv_ThongKe.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgv_ThongKe.ClearSelection();

                if (dgv_ThongKe.Columns.Contains("MaHoaDon"))
                    dgv_ThongKe.Columns["MaHoaDon"].HeaderText = "Mã hóa đơn";
                if (dgv_ThongKe.Columns.Contains("NgayLap"))
                    dgv_ThongKe.Columns["NgayLap"].HeaderText = "Ngày lập";
                if (dgv_ThongKe.Columns.Contains("TenSach"))
                    dgv_ThongKe.Columns["TenSach"].HeaderText = "Tên sách";
                if (dgv_ThongKe.Columns.Contains("SoLuong"))
                    dgv_ThongKe.Columns["SoLuong"].HeaderText = "Số lượng";
                if (dgv_ThongKe.Columns.Contains("Gia"))
                    dgv_ThongKe.Columns["Gia"].HeaderText = "Giá";
                if (dgv_ThongKe.Columns.Contains("ThanhTien"))
                    dgv_ThongKe.Columns["ThanhTien"].HeaderText = "Thành tiền";
                if (dgv_ThongKe.Columns.Contains("TenTheLoai"))
                    dgv_ThongKe.Columns["TenTheLoai"].HeaderText = "Thể loại";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải thống kê chi tiết hóa đơn: " + ex.Message);
            }
        }

        private void dgv_ThongKe_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
    }
}
