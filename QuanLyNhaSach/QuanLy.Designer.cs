namespace GUI_Bookstore
{
    partial class QuanLy
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            cbb_QLS_Theloai = new ComboBox();
            txb_QLS_Gia = new TextBox();
            lbl_QLS_Gia = new Label();
            lbl_QLS_Soluong = new Label();
            nud_QLS_Soluong = new NumericUpDown();
            lbl_QLS_Nhaxuatban = new Label();
            lbl_QLS_Tacgia = new Label();
            lbl_QLS_Theloai = new Label();
            lbl_QLS_Tensach = new Label();
            dgv_QLS = new DataGridView();
            txb_QLS_Nhaxuatban = new TextBox();
            txb_QLS_Tacgia = new TextBox();
            txb_QLS_Tensach = new TextBox();
            but_QLS_Timkiem = new Button();
            but_QLS_Sua = new Button();
            but_QLS_Xoa = new Button();
            but_QLS_Them = new Button();
            tabPage2 = new TabPage();
            but_LS_Xoa = new Button();
            but_LS_Sua = new Button();
            but_LS_Them = new Button();
            lbl_LS_Loaisach = new Label();
            txb_LS_Loaisach = new TextBox();
            dgv_LS = new DataGridView();
            tabPage3 = new TabPage();
            but_HD_Chitiet = new Button();
            but_HD_Xoa = new Button();
            but_HD_Them = new Button();
            txb_HD_Sdt = new TextBox();
            txb_HD_Tenkhachhang = new TextBox();
            lbl_HD_Sdt = new Label();
            lbl_HD_Tenkhachhang = new Label();
            lbl_HD_Ngay = new Label();
            date_HD_Ngay = new DateTimePicker();
            dataGridView1 = new DataGridView();
            tabPage4 = new TabPage();
            dgv_KH = new DataGridView();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nud_QLS_Soluong).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgv_QLS).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv_LS).BeginInit();
            tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            tabPage4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv_KH).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Controls.Add(tabPage4);
            tabControl1.Location = new Point(26, 26);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1000, 593);
            tabControl1.TabIndex = 1;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(cbb_QLS_Theloai);
            tabPage1.Controls.Add(txb_QLS_Gia);
            tabPage1.Controls.Add(lbl_QLS_Gia);
            tabPage1.Controls.Add(lbl_QLS_Soluong);
            tabPage1.Controls.Add(nud_QLS_Soluong);
            tabPage1.Controls.Add(lbl_QLS_Nhaxuatban);
            tabPage1.Controls.Add(lbl_QLS_Tacgia);
            tabPage1.Controls.Add(lbl_QLS_Theloai);
            tabPage1.Controls.Add(lbl_QLS_Tensach);
            tabPage1.Controls.Add(dgv_QLS);
            tabPage1.Controls.Add(txb_QLS_Nhaxuatban);
            tabPage1.Controls.Add(txb_QLS_Tacgia);
            tabPage1.Controls.Add(txb_QLS_Tensach);
            tabPage1.Controls.Add(but_QLS_Timkiem);
            tabPage1.Controls.Add(but_QLS_Sua);
            tabPage1.Controls.Add(but_QLS_Xoa);
            tabPage1.Controls.Add(but_QLS_Them);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(992, 560);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Quản lý";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // cbb_QLS_Theloai
            // 
            cbb_QLS_Theloai.FormattingEnabled = true;
            cbb_QLS_Theloai.Location = new Point(96, 443);
            cbb_QLS_Theloai.Name = "cbb_QLS_Theloai";
            cbb_QLS_Theloai.Size = new Size(137, 28);
            cbb_QLS_Theloai.TabIndex = 18;
            // 
            // txb_QLS_Gia
            // 
            txb_QLS_Gia.Location = new Point(619, 446);
            txb_QLS_Gia.Name = "txb_QLS_Gia";
            txb_QLS_Gia.Size = new Size(125, 27);
            txb_QLS_Gia.TabIndex = 16;
            txb_QLS_Gia.TextChanged += txb_QLS_Gia_TextChanged;
            // 
            // lbl_QLS_Gia
            // 
            lbl_QLS_Gia.AutoSize = true;
            lbl_QLS_Gia.Location = new Point(535, 449);
            lbl_QLS_Gia.Name = "lbl_QLS_Gia";
            lbl_QLS_Gia.Size = new Size(31, 20);
            lbl_QLS_Gia.TabIndex = 15;
            lbl_QLS_Gia.Text = "Giá";
            // 
            // lbl_QLS_Soluong
            // 
            lbl_QLS_Soluong.AutoSize = true;
            lbl_QLS_Soluong.Location = new Point(535, 376);
            lbl_QLS_Soluong.Name = "lbl_QLS_Soluong";
            lbl_QLS_Soluong.Size = new Size(69, 20);
            lbl_QLS_Soluong.TabIndex = 14;
            lbl_QLS_Soluong.Text = "Số lượng";
            // 
            // nud_QLS_Soluong
            // 
            nud_QLS_Soluong.Location = new Point(619, 374);
            nud_QLS_Soluong.Name = "nud_QLS_Soluong";
            nud_QLS_Soluong.Size = new Size(69, 27);
            nud_QLS_Soluong.TabIndex = 13;
            // 
            // lbl_QLS_Nhaxuatban
            // 
            lbl_QLS_Nhaxuatban.AutoSize = true;
            lbl_QLS_Nhaxuatban.Location = new Point(243, 446);
            lbl_QLS_Nhaxuatban.Name = "lbl_QLS_Nhaxuatban";
            lbl_QLS_Nhaxuatban.Size = new Size(97, 20);
            lbl_QLS_Nhaxuatban.TabIndex = 12;
            lbl_QLS_Nhaxuatban.Text = "Nhà xuất bản";
            // 
            // lbl_QLS_Tacgia
            // 
            lbl_QLS_Tacgia.AutoSize = true;
            lbl_QLS_Tacgia.Location = new Point(278, 376);
            lbl_QLS_Tacgia.Name = "lbl_QLS_Tacgia";
            lbl_QLS_Tacgia.Size = new Size(55, 20);
            lbl_QLS_Tacgia.TabIndex = 11;
            lbl_QLS_Tacgia.Text = "Tác giả";
            // 
            // lbl_QLS_Theloai
            // 
            lbl_QLS_Theloai.AutoSize = true;
            lbl_QLS_Theloai.Location = new Point(20, 450);
            lbl_QLS_Theloai.Name = "lbl_QLS_Theloai";
            lbl_QLS_Theloai.Size = new Size(62, 20);
            lbl_QLS_Theloai.TabIndex = 10;
            lbl_QLS_Theloai.Text = "Thể loại";
            // 
            // lbl_QLS_Tensach
            // 
            lbl_QLS_Tensach.AutoSize = true;
            lbl_QLS_Tensach.Location = new Point(20, 376);
            lbl_QLS_Tensach.Name = "lbl_QLS_Tensach";
            lbl_QLS_Tensach.Size = new Size(65, 20);
            lbl_QLS_Tensach.TabIndex = 9;
            lbl_QLS_Tensach.Text = "Tên sách";
            // 
            // dgv_QLS
            // 
            dgv_QLS.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_QLS.Location = new Point(20, 21);
            dgv_QLS.Name = "dgv_QLS";
            dgv_QLS.RowHeadersWidth = 51;
            dgv_QLS.Size = new Size(955, 318);
            dgv_QLS.TabIndex = 8;
            // 
            // txb_QLS_Nhaxuatban
            // 
            txb_QLS_Nhaxuatban.Location = new Point(346, 443);
            txb_QLS_Nhaxuatban.Name = "txb_QLS_Nhaxuatban";
            txb_QLS_Nhaxuatban.Size = new Size(148, 27);
            txb_QLS_Nhaxuatban.TabIndex = 7;
            // 
            // txb_QLS_Tacgia
            // 
            txb_QLS_Tacgia.Location = new Point(346, 373);
            txb_QLS_Tacgia.Name = "txb_QLS_Tacgia";
            txb_QLS_Tacgia.Size = new Size(148, 27);
            txb_QLS_Tacgia.TabIndex = 6;
            // 
            // txb_QLS_Tensach
            // 
            txb_QLS_Tensach.Location = new Point(96, 373);
            txb_QLS_Tensach.Name = "txb_QLS_Tensach";
            txb_QLS_Tensach.Size = new Size(137, 27);
            txb_QLS_Tensach.TabIndex = 4;
            txb_QLS_Tensach.TextChanged += txb_QLS_Tensach_TextChanged;
            // 
            // but_QLS_Timkiem
            // 
            but_QLS_Timkiem.Location = new Point(895, 424);
            but_QLS_Timkiem.Name = "but_QLS_Timkiem";
            but_QLS_Timkiem.Size = new Size(80, 65);
            but_QLS_Timkiem.TabIndex = 3;
            but_QLS_Timkiem.Text = "Tìm kiếm";
            but_QLS_Timkiem.UseVisualStyleBackColor = true;
            but_QLS_Timkiem.Click += but_QLS_Timkiem_Click;
            // 
            // but_QLS_Sua
            // 
            but_QLS_Sua.Location = new Point(780, 427);
            but_QLS_Sua.Name = "but_QLS_Sua";
            but_QLS_Sua.Size = new Size(77, 59);
            but_QLS_Sua.TabIndex = 2;
            but_QLS_Sua.Text = "Sửa";
            but_QLS_Sua.UseVisualStyleBackColor = true;
            but_QLS_Sua.Click += but_QLS_Sua_Click;
            // 
            // but_QLS_Xoa
            // 
            but_QLS_Xoa.Location = new Point(895, 345);
            but_QLS_Xoa.Name = "but_QLS_Xoa";
            but_QLS_Xoa.Size = new Size(80, 62);
            but_QLS_Xoa.TabIndex = 1;
            but_QLS_Xoa.Text = "Xoá";
            but_QLS_Xoa.UseVisualStyleBackColor = true;
            but_QLS_Xoa.Click += but_QLS_Xoa_Click_1;
            // 
            // but_QLS_Them
            // 
            but_QLS_Them.Location = new Point(778, 345);
            but_QLS_Them.Name = "but_QLS_Them";
            but_QLS_Them.Size = new Size(79, 62);
            but_QLS_Them.TabIndex = 0;
            but_QLS_Them.Text = "Thêm";
            but_QLS_Them.UseVisualStyleBackColor = true;
            but_QLS_Them.Click += but_QLS_Them_Click;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(but_LS_Xoa);
            tabPage2.Controls.Add(but_LS_Sua);
            tabPage2.Controls.Add(but_LS_Them);
            tabPage2.Controls.Add(lbl_LS_Loaisach);
            tabPage2.Controls.Add(txb_LS_Loaisach);
            tabPage2.Controls.Add(dgv_LS);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(992, 560);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Loại sách";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // but_LS_Xoa
            // 
            but_LS_Xoa.Location = new Point(415, 480);
            but_LS_Xoa.Name = "but_LS_Xoa";
            but_LS_Xoa.Size = new Size(116, 49);
            but_LS_Xoa.TabIndex = 5;
            but_LS_Xoa.Text = "Xoá";
            but_LS_Xoa.UseVisualStyleBackColor = true;
            but_LS_Xoa.Click += but_LS_Xoa_Click;
            // 
            // but_LS_Sua
            // 
            but_LS_Sua.Location = new Point(250, 480);
            but_LS_Sua.Name = "but_LS_Sua";
            but_LS_Sua.Size = new Size(116, 49);
            but_LS_Sua.TabIndex = 4;
            but_LS_Sua.Text = "Sửa";
            but_LS_Sua.UseVisualStyleBackColor = true;
            // 
            // but_LS_Them
            // 
            but_LS_Them.Location = new Point(93, 480);
            but_LS_Them.Name = "but_LS_Them";
            but_LS_Them.Size = new Size(116, 49);
            but_LS_Them.TabIndex = 3;
            but_LS_Them.Text = "Thêm";
            but_LS_Them.UseVisualStyleBackColor = true;
            but_LS_Them.Click += but_LS_Them_Click_1;
            // 
            // lbl_LS_Loaisach
            // 
            lbl_LS_Loaisach.AutoSize = true;
            lbl_LS_Loaisach.Location = new Point(84, 428);
            lbl_LS_Loaisach.Name = "lbl_LS_Loaisach";
            lbl_LS_Loaisach.Size = new Size(70, 20);
            lbl_LS_Loaisach.TabIndex = 2;
            lbl_LS_Loaisach.Text = "Loại sách";
            // 
            // txb_LS_Loaisach
            // 
            txb_LS_Loaisach.Location = new Point(159, 425);
            txb_LS_Loaisach.Name = "txb_LS_Loaisach";
            txb_LS_Loaisach.Size = new Size(372, 27);
            txb_LS_Loaisach.TabIndex = 1;
            // 
            // dgv_LS
            // 
            dgv_LS.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_LS.Location = new Point(27, 26);
            dgv_LS.Name = "dgv_LS";
            dgv_LS.RowHeadersWidth = 51;
            dgv_LS.Size = new Size(940, 364);
            dgv_LS.TabIndex = 0;
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(but_HD_Chitiet);
            tabPage3.Controls.Add(but_HD_Xoa);
            tabPage3.Controls.Add(but_HD_Them);
            tabPage3.Controls.Add(txb_HD_Sdt);
            tabPage3.Controls.Add(txb_HD_Tenkhachhang);
            tabPage3.Controls.Add(lbl_HD_Sdt);
            tabPage3.Controls.Add(lbl_HD_Tenkhachhang);
            tabPage3.Controls.Add(lbl_HD_Ngay);
            tabPage3.Controls.Add(date_HD_Ngay);
            tabPage3.Controls.Add(dataGridView1);
            tabPage3.Location = new Point(4, 29);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(992, 560);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Hoá đơn";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // but_HD_Chitiet
            // 
            but_HD_Chitiet.Location = new Point(845, 443);
            but_HD_Chitiet.Name = "but_HD_Chitiet";
            but_HD_Chitiet.Size = new Size(91, 78);
            but_HD_Chitiet.TabIndex = 9;
            but_HD_Chitiet.Text = "Chi tiết";
            but_HD_Chitiet.UseVisualStyleBackColor = true;
            but_HD_Chitiet.Click += but_HD_Chitiet_Click;
            // 
            // but_HD_Xoa
            // 
            but_HD_Xoa.Location = new Point(670, 443);
            but_HD_Xoa.Name = "but_HD_Xoa";
            but_HD_Xoa.Size = new Size(91, 78);
            but_HD_Xoa.TabIndex = 8;
            but_HD_Xoa.Text = "Xoá";
            but_HD_Xoa.UseVisualStyleBackColor = true;
            // 
            // but_HD_Them
            // 
            but_HD_Them.Location = new Point(498, 443);
            but_HD_Them.Name = "but_HD_Them";
            but_HD_Them.Size = new Size(91, 78);
            but_HD_Them.TabIndex = 7;
            but_HD_Them.Text = "Thêm";
            but_HD_Them.UseVisualStyleBackColor = true;
            but_HD_Them.Click += but_HD_Them_Click_1;
            // 
            // txb_HD_Sdt
            // 
            txb_HD_Sdt.Location = new Point(123, 527);
            txb_HD_Sdt.Name = "txb_HD_Sdt";
            txb_HD_Sdt.Size = new Size(250, 27);
            txb_HD_Sdt.TabIndex = 6;
            // 
            // txb_HD_Tenkhachhang
            // 
            txb_HD_Tenkhachhang.Location = new Point(123, 478);
            txb_HD_Tenkhachhang.Name = "txb_HD_Tenkhachhang";
            txb_HD_Tenkhachhang.Size = new Size(250, 27);
            txb_HD_Tenkhachhang.TabIndex = 5;
            // 
            // lbl_HD_Sdt
            // 
            lbl_HD_Sdt.AutoSize = true;
            lbl_HD_Sdt.Location = new Point(6, 530);
            lbl_HD_Sdt.Name = "lbl_HD_Sdt";
            lbl_HD_Sdt.Size = new Size(97, 20);
            lbl_HD_Sdt.TabIndex = 4;
            lbl_HD_Sdt.Text = "Số điện thoại";
            // 
            // lbl_HD_Tenkhachhang
            // 
            lbl_HD_Tenkhachhang.AutoSize = true;
            lbl_HD_Tenkhachhang.Location = new Point(6, 481);
            lbl_HD_Tenkhachhang.Name = "lbl_HD_Tenkhachhang";
            lbl_HD_Tenkhachhang.Size = new Size(111, 20);
            lbl_HD_Tenkhachhang.TabIndex = 3;
            lbl_HD_Tenkhachhang.Text = "Tên khách hàng";
            // 
            // lbl_HD_Ngay
            // 
            lbl_HD_Ngay.AutoSize = true;
            lbl_HD_Ngay.Location = new Point(56, 435);
            lbl_HD_Ngay.Name = "lbl_HD_Ngay";
            lbl_HD_Ngay.Size = new Size(44, 20);
            lbl_HD_Ngay.TabIndex = 2;
            lbl_HD_Ngay.Text = "Ngày";
            // 
            // date_HD_Ngay
            // 
            date_HD_Ngay.Location = new Point(123, 430);
            date_HD_Ngay.Name = "date_HD_Ngay";
            date_HD_Ngay.Size = new Size(250, 27);
            date_HD_Ngay.TabIndex = 1;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(27, 21);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(928, 391);
            dataGridView1.TabIndex = 0;
            // 
            // tabPage4
            // 
            tabPage4.Controls.Add(dgv_KH);
            tabPage4.Location = new Point(4, 29);
            tabPage4.Name = "tabPage4";
            tabPage4.Padding = new Padding(3);
            tabPage4.Size = new Size(992, 560);
            tabPage4.TabIndex = 3;
            tabPage4.Text = "Khách hàng";
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // dgv_KH
            // 
            dgv_KH.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_KH.Location = new Point(28, 23);
            dgv_KH.Name = "dgv_KH";
            dgv_KH.RowHeadersWidth = 51;
            dgv_KH.Size = new Size(935, 414);
            dgv_KH.TabIndex = 0;
            dgv_KH.CellContentClick += dgv_KH_CellContentClick;
            // 
            // QuanLy
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1059, 623);
            Controls.Add(tabControl1);
            Name = "QuanLy";
            Text = "Quản Lý Nhà Sách";
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nud_QLS_Soluong).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgv_QLS).EndInit();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgv_LS).EndInit();
            tabPage3.ResumeLayout(false);
            tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            tabPage4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgv_KH).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TextBox txb_QLS_Nhaxuatban;
        private TextBox txb_QLS_Tacgia;
        private TextBox txb_QLS_Tensach;
        private Button but_QLS_Timkiem;
        private Button but_QLS_Sua;
        private Button but_QLS_Xoa;
        private Button but_QLS_Them;
        private DataGridView dgv_QLS;
        private Label lbl_QLS_Nhaxuatban;
        private Label lbl_QLS_Tacgia;
        private Label lbl_QLS_Theloai;
        private Label lbl_QLS_Tensach;
        private TextBox txb_QLS_Gia;
        private Label lbl_QLS_Gia;
        private Label lbl_QLS_Soluong;
        private NumericUpDown nud_QLS_Soluong;
        private ComboBox cbb_QLS_Theloai;
        private TabPage tabPage3;
        private Button but_LS_Xoa;
        private Button but_LS_Sua;
        private Button but_LS_Them;
        private Label lbl_LS_Loaisach;
        private TextBox txb_LS_Loaisach;
        private DataGridView dgv_LS;
        private TextBox txb_HD_Sdt;
        private TextBox txb_HD_Tenkhachhang;
        private Label lbl_HD_Sdt;
        private Label lbl_HD_Tenkhachhang;
        private Label lbl_HD_Ngay;
        private DateTimePicker date_HD_Ngay;
        private DataGridView dataGridView1;
        private Button but_HD_Xoa;
        private Button but_HD_Them;
        private TabPage tabPage4;
        private DataGridView dgv_KH;
        private Button but_HD_Chitiet;
    }
}