using System;
using System.Data;
using System.Windows.Forms;
using BUS_Bookstore;

namespace GUI_Bookstore
{
    public partial class User : Form
    {
        public User()
        {
            InitializeComponent();
            this.Load += User_Load;
        }

        private void User_Load(object? sender, EventArgs e)
        {
            try
            {
                dgv_User_Nhasach.AutoGenerateColumns = true;
                dgv_User_Nhasach.DataSource = SachBus.LoadAllSach();
                dgv_User_Nhasach.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgv_User_Nhasach.ReadOnly = true;
                dgv_User_Nhasach.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgv_User_Nhasach.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách sách: " + ex.Message);
            }
        }
    }
}
