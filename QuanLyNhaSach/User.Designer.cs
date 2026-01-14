namespace GUI_Bookstore
{
    partial class User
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
            dgv_User_Nhasach = new DataGridView();
            lbl_User_Nhasach = new Label();
            ((System.ComponentModel.ISupportInitialize)dgv_User_Nhasach).BeginInit();
            SuspendLayout();
            // 
            // dgv_User_Nhasach
            // 
            dgv_User_Nhasach.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_User_Nhasach.Location = new Point(26, 76);
            dgv_User_Nhasach.Name = "dgv_User_Nhasach";
            dgv_User_Nhasach.RowHeadersWidth = 51;
            dgv_User_Nhasach.Size = new Size(937, 439);
            dgv_User_Nhasach.TabIndex = 0;
            // 
            // lbl_User_Nhasach
            // 
            lbl_User_Nhasach.AutoSize = true;
            lbl_User_Nhasach.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_User_Nhasach.Location = new Point(417, 9);
            lbl_User_Nhasach.Name = "lbl_User_Nhasach";
            lbl_User_Nhasach.Size = new Size(163, 46);
            lbl_User_Nhasach.TabIndex = 1;
            lbl_User_Nhasach.Text = "Nhà sách";
            // 
            // User
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(995, 548);
            Controls.Add(lbl_User_Nhasach);
            Controls.Add(dgv_User_Nhasach);
            Name = "User";
            Text = "User";
            ((System.ComponentModel.ISupportInitialize)dgv_User_Nhasach).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgv_User_Nhasach;
        private Label lbl_User_Nhasach;
    }
}