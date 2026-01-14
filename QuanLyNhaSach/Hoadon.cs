using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using BUS_Bookstore;
using DTO_Bookstore;

namespace GUI_Bookstore
{
    public partial class Hoadon : Form
    {
        private readonly int? _maHoaDon;
        private DataTable _dtSach;

        public Hoadon()
        {
            InitializeComponent();
        }

        public Hoadon(int maHoaDon) : this()
        {
            _maHoaDon = maHoaDon;
        }

        private void Hoadon_Load(object sender, EventArgs e)
        {
            if (_maHoaDon.HasValue)
                Text = $"Chi tiết hóa đơn #{_maHoaDon.Value}";

            try
            {
                _dtSach = SachBus.LoadAllSach();
                cbb_HD_Tensach.DisplayMember = "TenSach";
                cbb_HD_Tensach.ValueMember = "MaSach";
                cbb_HD_Tensach.DataSource = _dtSach;
                cbb_HD_Tensach.DropDownStyle = ComboBoxStyle.DropDownList;

                // Load existing details for this invoice
                if (_maHoaDon.HasValue)
                {
                    dgv_HD.AutoGenerateColumns = true;
                    dgv_HD.DataSource = ChiTietHoaDonBus.LoadByHoaDon(_maHoaDon.Value);
                    dgv_HD.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dgv_HD.ReadOnly = true;
                    dgv_HD.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                }

                nud_HD_Soluong.Minimum = 1;
                SetQuantityMaxFromCurrentBook();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }

            cbb_HD_Tensach.SelectedIndexChanged += cbb_HD_Tensach_SelectedIndexChanged;
            dgv_HD.SelectionChanged += dgv_HD_SelectionChanged;

            // Ensure the "Thêm" button on this form is wired to this handler
            but_HD_Them.Click += but_HDCT_Them_Click;
        }

        private void dgv_HD_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgv_HD.CurrentRow == null) return;

            var row = dgv_HD.CurrentRow;
            var tenSach = row.Cells["TenSach"]?.Value?.ToString();
            var soLuongObj = row.Cells["SoLuong"]?.Value;

            // Reflect selected detail into controls
            if (!string.IsNullOrWhiteSpace(tenSach))
            {
                // Select the matching book in combo box
                if (_dtSach != null)
                {
                    for (int i = 0; i < _dtSach.Rows.Count; i++)
                    {
                        var name = _dtSach.Rows[i]["TenSach"]?.ToString();
                        if (string.Equals(name?.Trim(), tenSach.Trim(), StringComparison.OrdinalIgnoreCase))
                        {
                            cbb_HD_Tensach.SelectedIndex = i;
                            break;
                        }
                    }
                }
            }

            if (soLuongObj != null && int.TryParse(soLuongObj.ToString(), out var sl) && sl > 0)
            {
                // Ensure within current max constraints
                if (sl < nud_HD_Soluong.Minimum) nud_HD_Soluong.Value = nud_HD_Soluong.Minimum;
                else if (sl > nud_HD_Soluong.Maximum) nud_HD_Soluong.Value = nud_HD_Soluong.Maximum;
                else nud_HD_Soluong.Value = sl;
            }
        }

        private void cbb_HD_Tensach_SelectedIndexChanged(object? sender, EventArgs e)
        {
            SetQuantityMaxFromCurrentBook();
        }

        private void SetQuantityMaxFromCurrentBook()
        {
            try
            {
                if (cbb_HD_Tensach.SelectedItem is DataRowView drv)
                {
                    var soLuongObj = drv.Row["SoLuong"];
                    if (soLuongObj != null && int.TryParse(soLuongObj.ToString(), out var sl) && sl > 0)
                    {
                        nud_HD_Soluong.Maximum = sl;
                        if (nud_HD_Soluong.Value < nud_HD_Soluong.Minimum)
                            nud_HD_Soluong.Value = nud_HD_Soluong.Minimum;
                        if (nud_HD_Soluong.Value > nud_HD_Soluong.Maximum)
                            nud_HD_Soluong.Value = nud_HD_Soluong.Maximum;
                    }
                    else
                    {
                        nud_HD_Soluong.Minimum = 0;
                        nud_HD_Soluong.Maximum = 0;
                        nud_HD_Soluong.Value = 0;
                    }
                }
            }
            catch
            {
                nud_HD_Soluong.Minimum = 1;
                nud_HD_Soluong.Maximum = 1;
                nud_HD_Soluong.Value = 1;
            }
        }

        // Lưu chi tiết vào DB và hiển thị lên dgv_HD
        private void but_HDCT_Them_Click(object? sender, EventArgs e)
        {
            if (!_maHoaDon.HasValue)
            {
                MessageBox.Show("Không có mã hóa đơn hợp lệ.");
                return;
            }

            if (cbb_HD_Tensach.SelectedItem is not DataRowView drv)
            {
                MessageBox.Show("Vui lòng chọn sách.");
                return;
            }

            var qty = (int)nud_HD_Soluong.Value;
            if (qty <= 0)
            {
                MessageBox.Show("Số lượng phải lớn hơn 0.");
                return;
            }

            var tenSach = drv.Row["TenSach"]?.ToString() ?? "";
            var giaStr = drv.Row["Gia"]?.ToString();

            if (!TryParseGia(giaStr, out var giaDonVi))
            {
                MessageBox.Show("Giá sách không hợp lệ.");
                return;
            }

            // Insert to DB
            var ct = new ChiTietHoaDon
            {
                MaHoaDon = _maHoaDon.Value,
                TenSach = tenSach,
                SoLuong = qty,
                Gia = giaDonVi
            };

            try
            {
                ChiTietHoaDonBus.AddChiTiet(ct);

                // Reload grid
                dgv_HD.DataSource = ChiTietHoaDonBus.LoadByHoaDon(_maHoaDon.Value);

                // Optional: reset quantity
                if (nud_HD_Soluong.Minimum <= 1 && nud_HD_Soluong.Maximum >= 1)
                    nud_HD_Soluong.Value = 1;

                MessageBox.Show("Đã thêm chi tiết hóa đơn.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể lưu chi tiết hóa đơn: " + ex.Message);
            }
        }

        private static bool TryParseGia(string? input, out decimal value)
        {
            value = 0m;
            if (string.IsNullOrWhiteSpace(input)) return false;

            // Remove common separators; DB stores Gia as string
            var cleaned = input.Replace(",", "").Replace(".", "").Trim();
            if (decimal.TryParse(cleaned, NumberStyles.Number, CultureInfo.InvariantCulture, out var v))
            {
                value = v;
                return true;
            }
            return decimal.TryParse(input, NumberStyles.Number, CultureInfo.CurrentCulture, out value);
        }

        private void but_HD_Thongke_Click(object sender, EventArgs e)
        {
            var frm = new ThongKe
            {
                StartPosition = FormStartPosition.CenterScreen
            };

            frm.FormClosed += (s, args) =>
            {
                this.Show();
            };

            this.Hide();
            frm.Show();
        }

        private void but_HD_Xoa_Click(object sender, EventArgs e)
        {
            if (!_maHoaDon.HasValue)
            {
                MessageBox.Show("Không có mã hóa đơn hợp lệ.");
                return;
            }
            if (dgv_HD.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một dòng chi tiết để xoá.");
                return;
            }

            var tenSach = dgv_HD.CurrentRow.Cells["TenSach"]?.Value?.ToString();
            if (string.IsNullOrWhiteSpace(tenSach))
            {
                MessageBox.Show("Không xác định được sách cần xoá.");
                return;
            }

            var confirm = MessageBox.Show($"Bạn có chắc muốn xoá chi tiết: {tenSach}?",
                                          "Xác nhận xoá",
                                          MessageBoxButtons.YesNo,
                                          MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;

            try
            {
                var ok = ChiTietHoaDonBus.DeleteChiTiet(_maHoaDon.Value, tenSach);
                if (ok)
                {
                    MessageBox.Show("Xoá chi tiết thành công.");
                    dgv_HD.DataSource = ChiTietHoaDonBus.LoadByHoaDon(_maHoaDon.Value);
                    dgv_HD.ClearSelection();
                }
                else
                {
                    MessageBox.Show("Không xoá được chi tiết (không tồn tại).");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể xoá chi tiết: " + ex.Message);
            }
        }
    }
}
