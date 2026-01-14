namespace GUI_Bookstore
{
    partial class ThongKe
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
            dgv_ThongKe = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgv_ThongKe).BeginInit();
            SuspendLayout();
            // 
            // dgv_ThongKe
            // 
            dgv_ThongKe.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_ThongKe.Location = new Point(12, 10);
            dgv_ThongKe.Name = "dgv_ThongKe";
            dgv_ThongKe.RowHeadersWidth = 51;
            dgv_ThongKe.Size = new Size(977, 439);
            dgv_ThongKe.TabIndex = 0;
            dgv_ThongKe.CellContentClick += dgv_ThongKe_CellContentClick;
            // 
            // ThongKe
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1001, 559);
            Controls.Add(dgv_ThongKe);
            Name = "ThongKe";
            Text = "ThongKe";
            ((System.ComponentModel.ISupportInitialize)dgv_ThongKe).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgv_ThongKe;
    }
}