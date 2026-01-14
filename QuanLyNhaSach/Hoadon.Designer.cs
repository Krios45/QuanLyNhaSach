namespace GUI_Bookstore
{
    partial class Hoadon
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
            dgv_HD = new DataGridView();
            lbl_HD_Chitiethoadon = new Label();
            lbl_HD_Tensach = new Label();
            but_HD_Them = new Button();
            but_HD_Xoa = new Button();
            cbb_HD_Tensach = new ComboBox();
            lbl_HD_Soluong = new Label();
            nud_HD_Soluong = new NumericUpDown();
            but_HD_Thongke = new Button();
            ((System.ComponentModel.ISupportInitialize)dgv_HD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nud_HD_Soluong).BeginInit();
            SuspendLayout();
            // 
            // dgv_HD
            // 
            dgv_HD.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_HD.Location = new Point(38, 89);
            dgv_HD.Name = "dgv_HD";
            dgv_HD.RowHeadersWidth = 51;
            dgv_HD.Size = new Size(751, 307);
            dgv_HD.TabIndex = 0;
            // 
            // lbl_HD_Chitiethoadon
            // 
            lbl_HD_Chitiethoadon.AutoSize = true;
            lbl_HD_Chitiethoadon.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_HD_Chitiethoadon.Location = new Point(264, 26);
            lbl_HD_Chitiethoadon.Name = "lbl_HD_Chitiethoadon";
            lbl_HD_Chitiethoadon.Size = new Size(292, 41);
            lbl_HD_Chitiethoadon.TabIndex = 1;
            lbl_HD_Chitiethoadon.Text = "CHI TIẾT HOÁ ĐƠN";
            // 
            // lbl_HD_Tensach
            // 
            lbl_HD_Tensach.AutoSize = true;
            lbl_HD_Tensach.Location = new Point(57, 442);
            lbl_HD_Tensach.Name = "lbl_HD_Tensach";
            lbl_HD_Tensach.Size = new Size(65, 20);
            lbl_HD_Tensach.TabIndex = 2;
            lbl_HD_Tensach.Text = "Tên sách";
            // 
            // but_HD_Them
            // 
            but_HD_Them.Location = new Point(92, 497);
            but_HD_Them.Name = "but_HD_Them";
            but_HD_Them.Size = new Size(96, 70);
            but_HD_Them.TabIndex = 5;
            but_HD_Them.Text = "Thêm";
            but_HD_Them.UseVisualStyleBackColor = true;
            // 
            // but_HD_Xoa
            // 
            but_HD_Xoa.Location = new Point(293, 497);
            but_HD_Xoa.Name = "but_HD_Xoa";
            but_HD_Xoa.Size = new Size(96, 70);
            but_HD_Xoa.TabIndex = 6;
            but_HD_Xoa.Text = "Xoá";
            but_HD_Xoa.UseVisualStyleBackColor = true;
            but_HD_Xoa.Click += but_HD_Xoa_Click;
            // 
            // cbb_HD_Tensach
            // 
            cbb_HD_Tensach.FormattingEnabled = true;
            cbb_HD_Tensach.Location = new Point(143, 434);
            cbb_HD_Tensach.Name = "cbb_HD_Tensach";
            cbb_HD_Tensach.Size = new Size(151, 28);
            cbb_HD_Tensach.TabIndex = 9;
            // 
            // lbl_HD_Soluong
            // 
            lbl_HD_Soluong.AutoSize = true;
            lbl_HD_Soluong.Location = new Point(381, 442);
            lbl_HD_Soluong.Name = "lbl_HD_Soluong";
            lbl_HD_Soluong.Size = new Size(69, 20);
            lbl_HD_Soluong.TabIndex = 16;
            lbl_HD_Soluong.Text = "Số lượng";
            // 
            // nud_HD_Soluong
            // 
            nud_HD_Soluong.Location = new Point(465, 440);
            nud_HD_Soluong.Name = "nud_HD_Soluong";
            nud_HD_Soluong.Size = new Size(69, 27);
            nud_HD_Soluong.TabIndex = 15;
            // 
            // but_HD_Thongke
            // 
            but_HD_Thongke.Location = new Point(507, 497);
            but_HD_Thongke.Name = "but_HD_Thongke";
            but_HD_Thongke.Size = new Size(96, 70);
            but_HD_Thongke.TabIndex = 17;
            but_HD_Thongke.Text = "Thống kê";
            but_HD_Thongke.UseVisualStyleBackColor = true;
            but_HD_Thongke.Click += but_HD_Thongke_Click;
            // 
            // Hoadon
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(830, 598);
            Controls.Add(but_HD_Thongke);
            Controls.Add(lbl_HD_Soluong);
            Controls.Add(nud_HD_Soluong);
            Controls.Add(cbb_HD_Tensach);
            Controls.Add(but_HD_Xoa);
            Controls.Add(but_HD_Them);
            Controls.Add(lbl_HD_Tensach);
            Controls.Add(lbl_HD_Chitiethoadon);
            Controls.Add(dgv_HD);
            Name = "Hoadon";
            Text = "Chi tiết hoá đơn";
            Load += Hoadon_Load;
            ((System.ComponentModel.ISupportInitialize)dgv_HD).EndInit();
            ((System.ComponentModel.ISupportInitialize)nud_HD_Soluong).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgv_HD;
        private Label lbl_HD_Chitiethoadon;
        private Label lbl_HD_Tensach;
        private Button but_HD_Them;
        private Button but_HD_Xoa;
        private Button button3;
        private ComboBox cbb_HD_Tensach;
        private Label lbl_HD_Soluong;
        private NumericUpDown nud_HD_Soluong;
        private Button but_HD_Thongke;
    }
}