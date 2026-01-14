using System;
using System.Data;
using System.Windows.Forms;
using BUS_Bookstore;
using DTO_Bookstore;
using Microsoft.Data.SqlClient;

namespace GUI_Bookstore
{
    public partial class QuanLy : Form
    {
        private int? _selectedMaHoaDon;

        public QuanLy()
        {
            InitializeComponent();
            this.Load += QuanLy_Load;

            // Gán sự kiện cho lưới hóa đơn và nút xóa
            dataGridView1.SelectionChanged += dataGridView1_SelectionChanged;
            but_HD_Xoa.Click += but_HD_Xoa_Click;
        }

        private void RefreshBooks()
        {
            try
            {
                dgv_QLS.AutoGenerateColumns = true;
                var dtSach = SachBus.LoadAllSach();
                dgv_QLS.DataSource = dtSach;
                dgv_QLS.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgv_QLS.ReadOnly = true;
                dgv_QLS.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgv_QLS.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách sách: " + ex.Message);
            }
        }

        private void RefreshInvoices()
        {
            try
            {
                dataGridView1.AutoGenerateColumns = true;
                var dt = BUS_Bookstore.HoaDonBus.LoadAllHoaDon();
                dataGridView1.DataSource = dt;
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridView1.ReadOnly = true;
                dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

                if (dataGridView1.Rows.Count > 0)
                    dataGridView1.Rows[0].Selected = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách hóa đơn: " + ex.Message);
            }
        }

        // MỚI: Load danh sách khách hàng vào dgv_KH
        private void RefreshCustomers()
        {
            try
            {
                dgv_KH.AutoGenerateColumns = true;
                var dt = BUS_Bookstore.HoaDonBus.LoadAllKhachHang();
                dgv_KH.DataSource = dt;
                dgv_KH.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgv_KH.ReadOnly = true;
                dgv_KH.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgv_KH.ClearSelection();

                if (dgv_KH.Columns.Contains("TenKhachHang"))
                    dgv_KH.Columns["TenKhachHang"].HeaderText = "Tên khách hàng";
                if (dgv_KH.Columns.Contains("SoDienThoai"))
                    dgv_KH.Columns["SoDienThoai"].HeaderText = "Số điện thoại";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách khách hàng: " + ex.Message);
            }
        }

        // Gán sự kiện này trong InitializeComponent hoặc Designer: dataGridView1.SelectionChanged += dataGridView1_SelectionChanged;
        private void dataGridView1_SelectionChanged(object? sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;

            var row = dataGridView1.CurrentRow;
            _selectedMaHoaDon = null;

            var idVal = row.Cells["MaHoaDon"].Value;
            if (idVal != null && int.TryParse(idVal.ToString(), out var id))
                _selectedMaHoaDon = id;

            txb_HD_Tenkhachhang.Text = row.Cells["TenKhachHang"].Value?.ToString() ?? "";
            txb_HD_Sdt.Text = row.Cells["SoDienThoai"].Value?.ToString() ?? "";

            if (DateTime.TryParse(row.Cells["NgayLap"].Value?.ToString(), out var ngay))
                date_HD_Ngay.Value = ngay;
        }

        private void QuanLy_Load(object? sender, EventArgs e)
        {
            try
            {
                RefreshBooks();

                // Categories for ComboBox
                var dtTheLoai = TheLoaiBus.LoadAllTheLoai();
                cbb_QLS_Theloai.DisplayMember = "TenTheLoai";
                cbb_QLS_Theloai.ValueMember = "MaTheLoai";
                cbb_QLS_Theloai.DataSource = dtTheLoai;
                cbb_QLS_Theloai.DropDownStyle = ComboBoxStyle.DropDownList;
                cbb_QLS_Theloai.SelectedIndex = dtTheLoai.Rows.Count > 0 ? 0 : -1;

                // Categories grid (tab Loại sách)
                dgv_LS.AutoGenerateColumns = true;
                dgv_LS.DataSource = TheLoaiBus.LoadAllTheLoai();
                dgv_LS.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgv_LS.ReadOnly = true;
                dgv_LS.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

                RefreshInvoices();   // hóa đơn
                RefreshCustomers();  // khách hàng
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu sách/thể loại: " + ex.Message);
            }
        }

        private void but_QLS_Them_Click(object sender, EventArgs e)
        {
            string TenSach = txb_QLS_Tensach.Text;
            string TacGia = txb_QLS_Tacgia.Text;
            string Gia = txb_QLS_Gia.Text;
            string NhaXuatBan = txb_QLS_Nhaxuatban.Text;

            // Validate category selection
            if (cbb_QLS_Theloai.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn thể loại hợp lệ.");
                return;
            }
            int MaTheLoai = Convert.ToInt32(cbb_QLS_Theloai.SelectedValue);

            int SoLuong = (int)nud_QLS_Soluong.Value;

            if (string.IsNullOrWhiteSpace(TenSach))
            {
                MessageBox.Show("Tên sách không được để trống.");
                return;
            }
            if (string.IsNullOrWhiteSpace(TacGia))
            {
                MessageBox.Show("Tác giả không được để trống.");
                return;
            }
            if (string.IsNullOrWhiteSpace(Gia))
            {
                MessageBox.Show("Giá không được để trống.");
                return;
            }

            var sach = new Sach
            {
                TenSach = TenSach,
                TacGia = TacGia,
                Gia = Gia,
                MaTheLoai = MaTheLoai,
                NhaXuatBan = NhaXuatBan,
                SoLuong = SoLuong
            };

            try
            {
                SachBus.AddSach(sach);
                MessageBox.Show("Thêm sách thành công.");
                var dt = SachBus.LoadAllSach();
                dgv_QLS.DataSource = dt;
                dgv_QLS.ClearSelection();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể thêm sách: " + ex.Message);
            }
        }
        private void txb_QLS_Tensach_TextChanged(object sender, EventArgs e) { }
        private void txb_QLS_Gia_TextChanged(object sender, EventArgs e) { }
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e) { }

        private void but_QLS_Xoa_Click_1(object sender, EventArgs e)
        {
            var tenSach = txb_QLS_Tensach.Text;
            if (string.IsNullOrWhiteSpace(tenSach))
            {
                MessageBox.Show("Vui lòng nhập tên sách để xoá.");
                return;
            }

            var confirm = MessageBox.Show($"Bạn có chắc muốn xoá sách: {tenSach}?",
                                          "Xác nhận xoá",
                                          MessageBoxButtons.YesNo,
                                          MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes)
                return;

            try
            {
                var ok = SachBus.DeleteSachByTenSach(tenSach);
                if (ok)
                {
                    MessageBox.Show("Xoá sách thành công.");
                    dgv_QLS.DataSource = SachBus.LoadAllSach();
                    dgv_QLS.ClearSelection();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy sách với tên đã nhập.");
                    ClearInputs();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể xoá sách: " + ex.Message);
            }
        }

        private void but_QLS_Sua_Click(object sender, EventArgs e)
        {
            var tenSach = txb_QLS_Tensach.Text?.Trim();
            var tacGia = txb_QLS_Tacgia.Text?.Trim();
            var gia = txb_QLS_Gia.Text?.Trim();
            var nhaXuatBan = txb_QLS_Nhaxuatban.Text?.Trim();
            var soLuong = (int)nud_QLS_Soluong.Value;

            if (string.IsNullOrWhiteSpace(tenSach))
            {
                MessageBox.Show("Vui lòng nhập tên sách cần sửa.");
                return;
            }
            if (cbb_QLS_Theloai.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn thể loại hợp lệ.");
                return;
            }
            int maTheLoai = Convert.ToInt32(cbb_QLS_Theloai.SelectedValue);

            if (string.IsNullOrWhiteSpace(tacGia))
            {
                MessageBox.Show("Tác giả không được để trống.");
                return;
            }
            if (string.IsNullOrWhiteSpace(gia))
            {
                MessageBox.Show("Giá không được để trống.");
                return;
            }

            var sach = new Sach
            {
                TenSach = tenSach,
                TacGia = tacGia,
                Gia = gia,
                MaTheLoai = maTheLoai,
                NhaXuatBan = nhaXuatBan,
                SoLuong = soLuong
            };

            try
            {
                var ok = SachBus.UpdateSachByTen(sach);
                if (ok)
                {
                    MessageBox.Show("Sửa sách thành công.");
                    dgv_QLS.DataSource = SachBus.LoadAllSach();
                    dgv_QLS.ClearSelection();
                    ClearInputs();

                }
                else
                {
                    MessageBox.Show("Không sửa được sách (không tìm thấy tên sách).");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể sửa sách: " + ex.Message);
            }
        }

        private void but_QLS_Timkiem_Click(object sender, EventArgs e)
        {
            var keyword = txb_QLS_Tensach.Text?.Trim();
            try
            {
                var dt = SachBus.SearchSachByTen(keyword);
                dgv_QLS.DataSource = dt;
                dgv_QLS.ClearSelection();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm sách: " + ex.Message);
            }
        }

        // Helper: clear input fields after add/delete/search
        private void ClearInputs()
        {
            txb_QLS_Tensach.Clear();
            txb_QLS_Tacgia.Clear();
            txb_QLS_Gia.Clear();
            txb_QLS_Nhaxuatban.Clear();
            if (cbb_QLS_Theloai.DataSource != null)
                cbb_QLS_Theloai.SelectedIndex = -1;
            else
                cbb_QLS_Theloai.Text = string.Empty;
            nud_QLS_Soluong.Value = nud_QLS_Soluong.Minimum;
        }
        private void but_LS_Them_Click_1(object sender, EventArgs e)
        {
            var tenTheLoai = txb_LS_Loaisach.Text?.Trim();
            if (string.IsNullOrWhiteSpace(tenTheLoai))
            {
                MessageBox.Show("Vui lòng nhập tên loại sách.");
                return;
            }

            try
            {
                var newId = TheLoaiBus.AddTheLoai(tenTheLoai);
                MessageBox.Show($"Thêm loại sách thành công (MaTheLoai={newId}).");

                // Refresh categories grid
                dgv_LS.DataSource = TheLoaiBus.LoadAllTheLoai();
                dgv_LS.ClearSelection();

                // Refresh ComboBox category list for books
                var dtTheLoai = TheLoaiBus.LoadAllTheLoai();
                cbb_QLS_Theloai.DisplayMember = "TenTheLoai";
                cbb_QLS_Theloai.ValueMember = "MaTheLoai";
                cbb_QLS_Theloai.DataSource = dtTheLoai;
                cbb_QLS_Theloai.SelectedIndex = -1;

                txb_LS_Loaisach.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể thêm loại sách: " + ex.Message);
            }
        }

        private void but_LS_Xoa_Click(object sender, EventArgs e)
        {
            var tenTheLoai = txb_LS_Loaisach.Text?.Trim();
            if (string.IsNullOrWhiteSpace(tenTheLoai))
            {
                MessageBox.Show("Vui lòng nhập tên thể loại cần xoá.");
                return;
            }

            var confirm = MessageBox.Show($"Bạn có chắc muốn xoá thể loại: {tenTheLoai}?",
                                          "Xác nhận xoá",
                                          MessageBoxButtons.YesNo,
                                          MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;

            try
            {
                var ok = TheLoaiBus.DeleteTheLoaiByTen(tenTheLoai);
                if (ok)
                {
                    MessageBox.Show("Xoá thể loại thành công.");

                    // Refresh grid
                    dgv_LS.DataSource = TheLoaiBus.LoadAllTheLoai();
                    dgv_LS.ClearSelection();

                    // Refresh ComboBox
                    var dtTheLoai = TheLoaiBus.LoadAllTheLoai();
                    cbb_QLS_Theloai.DisplayMember = "TenTheLoai";
                    cbb_QLS_Theloai.ValueMember = "MaTheLoai";
                    cbb_QLS_Theloai.DataSource = dtTheLoai;
                    cbb_QLS_Theloai.SelectedIndex = dtTheLoai.Rows.Count > 0 ? 0 : -1;

                    txb_LS_Loaisach.Clear();
                }
                else
                {
                    MessageBox.Show("Không xoá được thể loại (không tồn tại hoặc đang được sử dụng).");
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show("Không thể xoá thể loại do ràng buộc dữ liệu hoặc lỗi SQL: " + sqlEx.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể xoá thể loại: " + ex.Message);
            }
        }
        private void but_HD_Them_Click_1(object sender, EventArgs e)
        {
            {
                var tenKh = txb_HD_Tenkhachhang.Text?.Trim();
                var sdt = txb_HD_Sdt.Text?.Trim();
                var ngay = date_HD_Ngay.Value;

                if (string.IsNullOrWhiteSpace(tenKh))
                {
                    MessageBox.Show("Vui lòng nhập tên khách hàng.");
                    return;
                }
                if (string.IsNullOrWhiteSpace(sdt))
                {
                    MessageBox.Show("Vui lòng nhập số điện thoại.");
                    return;
                }

                var hd = new DTO_Bookstore.HoaDon
                {
                    TenKhachHang = tenKh,
                    SoDienThoai = sdt,
                    NgayLap = ngay
                };

                try
                {
                    var maHd = BUS_Bookstore.HoaDonBus.TaoHoaDon(hd);
                    MessageBox.Show($"Thêm hóa đơn thành công (MaHoaDon={maHd}).");

                    // Refresh danh sách hóa đơn trên dgv_HD
                    RefreshInvoices();
                    RefreshCustomers();

                    // Clear inputs
                    txb_HD_Tenkhachhang.Clear();
                    txb_HD_Sdt.Clear();
                    date_HD_Ngay.Value = DateTime.Now;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không thể thêm hóa đơn: " + ex.Message);
                }
            }
        }

        // Handler nút Xóa hóa đơn (gán Click = but_HD_Xoa_Click trong Designer)
        private void but_HD_Xoa_Click(object sender, EventArgs e)
        {
            if (_selectedMaHoaDon is not int maHd)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần xóa trong danh sách.");
                return;
            }

            var confirm = MessageBox.Show($"Bạn có chắc muốn xóa hóa đơn: {maHd}?",
                                          "Xác nhận xóa",
                                          MessageBoxButtons.YesNo,
                                          MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;

            try
            {
                var ok = BUS_Bookstore.HoaDonBus.XoaHoaDon(maHd);
                if (ok)
                {
                    MessageBox.Show("Xóa hóa đơn thành công.");
                    RefreshInvoices();

                    // Clear inputs
                    _selectedMaHoaDon = null;
                    txb_HD_Tenkhachhang.Clear();
                    txb_HD_Sdt.Clear();
                    date_HD_Ngay.Value = DateTime.Now;
                }
                else
                {
                    MessageBox.Show("Không xóa được hóa đơn (không tồn tại).");
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show("Không thể xóa hóa đơn do lỗi SQL: " + sqlEx.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể xóa hóa đơn: " + ex.Message);
            }
        }

        private void dgv_KH_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void but_HD_Chitiet_Click(object sender, EventArgs e)
        {
            if (_selectedMaHoaDon is not int maHd)
            {
                MessageBox.Show("Vui lòng chọn một hóa đơn trước khi xem chi tiết.");
                return;
            }

            var detailForm = new Hoadon(maHd)
            {
                StartPosition = FormStartPosition.CenterScreen
            };

            detailForm.FormClosed += (s, args) =>
            {
                this.Show();
                RefreshInvoices(); // ensure dgv_HD is up to date
            };

            this.Hide();
            detailForm.Show();
        }
    }
}

