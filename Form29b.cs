using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace WinFormsApp29
{
    public partial class frmProductCatalog : Form
    {
        public class SimpleProduct
        {
            public string MaSP { get; set; }
            public string TenSP { get; set; }
            public decimal DonGia { get; set; }
        }

        private BindingList<SimpleProduct> list = new BindingList<SimpleProduct>();
        private int count = 1;

        public frmProductCatalog()
        {
            InitializeComponent();
        }

        private void frmProductCatalog_Load(object sender, EventArgs e)
        {
            list.Add(new SimpleProduct { MaSP = "SP001", TenSP = "Sữa tươi Vinamilk 1L", DonGia = 32000 });
            list.Add(new SimpleProduct { MaSP = "SP002", TenSP = "Gạo ST25 Túi 5kg", DonGia = 185000 });
            dgvCatalog.DataSource = list;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || !decimal.TryParse(txtPrice.Text, out decimal price))
            {
                MessageBox.Show("Dữ liệu không hợp lệ!");
                return;
            }

            count++;
            list.Add(new SimpleProduct
            {
                MaSP = "SP" + count.ToString("D3"),
                TenSP = txtName.Text.Trim(),
                DonGia = price
            });

            txtName.Clear();
            txtPrice.Clear();
        }
    }
}