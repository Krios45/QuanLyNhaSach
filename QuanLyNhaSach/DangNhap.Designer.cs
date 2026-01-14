namespace QuanLyNhaSach
{
    partial class DangNhap
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lbl_DN_taikhoan = new Label();
            lbl_DN_matkhau = new Label();
            txb_DN_Taikhoan = new TextBox();
            txb_DN_Matkhau = new TextBox();
            but_DN_Dangnhap = new Button();
            but_DN_Thoat = new Button();
            lbl_DN_Dangnhap = new Label();
            SuspendLayout();
            // 
            // lbl_DN_taikhoan
            // 
            lbl_DN_taikhoan.AutoSize = true;
            lbl_DN_taikhoan.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_DN_taikhoan.Location = new Point(238, 121);
            lbl_DN_taikhoan.Name = "lbl_DN_taikhoan";
            lbl_DN_taikhoan.Size = new Size(94, 28);
            lbl_DN_taikhoan.TabIndex = 0;
            lbl_DN_taikhoan.Text = "Tài khoản";
            // 
            // lbl_DN_matkhau
            // 
            lbl_DN_matkhau.AutoSize = true;
            lbl_DN_matkhau.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_DN_matkhau.Location = new Point(238, 174);
            lbl_DN_matkhau.Name = "lbl_DN_matkhau";
            lbl_DN_matkhau.Size = new Size(94, 28);
            lbl_DN_matkhau.TabIndex = 1;
            lbl_DN_matkhau.Text = "Mật khẩu";
            // 
            // txb_DN_Taikhoan
            // 
            txb_DN_Taikhoan.Location = new Point(378, 125);
            txb_DN_Taikhoan.Name = "txb_DN_Taikhoan";
            txb_DN_Taikhoan.Size = new Size(218, 27);
            txb_DN_Taikhoan.TabIndex = 2;
            // 
            // txb_DN_Matkhau
            // 
            txb_DN_Matkhau.Location = new Point(378, 178);
            txb_DN_Matkhau.Name = "txb_DN_Matkhau";
            txb_DN_Matkhau.Size = new Size(218, 27);
            txb_DN_Matkhau.TabIndex = 3;
            txb_DN_Matkhau.TextChanged += txb_DN_Matkhau_TextChanged;
            // 
            // but_DN_Dangnhap
            // 
            but_DN_Dangnhap.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            but_DN_Dangnhap.Location = new Point(287, 248);
            but_DN_Dangnhap.Name = "but_DN_Dangnhap";
            but_DN_Dangnhap.Size = new Size(117, 46);
            but_DN_Dangnhap.TabIndex = 4;
            but_DN_Dangnhap.Text = "Đăng nhập";
            but_DN_Dangnhap.UseVisualStyleBackColor = true;
            but_DN_Dangnhap.Click += but_DN_Dangnhap_Click;
            // 
            // but_DN_Thoat
            // 
            but_DN_Thoat.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            but_DN_Thoat.Location = new Point(443, 248);
            but_DN_Thoat.Name = "but_DN_Thoat";
            but_DN_Thoat.Size = new Size(114, 46);
            but_DN_Thoat.TabIndex = 5;
            but_DN_Thoat.Text = "Thoát";
            but_DN_Thoat.UseVisualStyleBackColor = true;
            but_DN_Thoat.Click += but_DN_Thoat_Click;
            // 
            // lbl_DN_Dangnhap
            // 
            lbl_DN_Dangnhap.AutoSize = true;
            lbl_DN_Dangnhap.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_DN_Dangnhap.Location = new Point(335, 48);
            lbl_DN_Dangnhap.Name = "lbl_DN_Dangnhap";
            lbl_DN_Dangnhap.Size = new Size(169, 41);
            lbl_DN_Dangnhap.TabIndex = 6;
            lbl_DN_Dangnhap.Text = "Đăng Nhập";
            // 
            // DangNhap
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lbl_DN_Dangnhap);
            Controls.Add(but_DN_Thoat);
            Controls.Add(but_DN_Dangnhap);
            Controls.Add(txb_DN_Matkhau);
            Controls.Add(txb_DN_Taikhoan);
            Controls.Add(lbl_DN_matkhau);
            Controls.Add(lbl_DN_taikhoan);
            Name = "DangNhap";
            Text = "Đăng Nhập";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl_DN_taikhoan;
        private Label lbl_DN_matkhau;
        private TextBox txb_DN_Taikhoan;
        private TextBox txb_DN_Matkhau;
        private Button but_DN_Dangnhap;
        private Button but_DN_Thoat;
        private Label lbl_DN_Dangnhap;
    }
}
