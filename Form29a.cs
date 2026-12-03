using System;
using System.Linq;
using System.Windows.Forms;

namespace WinFormsApp29
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        // SCENARIO A: Hàm mở Form con chuẩn MDI (tránh mở trùng lặp nhiều cửa sổ giống nhau)
        private void OpenChildForm<T>() where T : Form, new()
        {
            // Kiểm tra trong danh sách MdiChildren xem Form kiểu T đã mở chưa
            Form existingForm = this.MdiChildren.FirstOrDefault(f => f is T);

            if (existingForm != null)
            {
                // Nếu đã mở -> đưa lên trên cùng
                existingForm.Activate();
            }
            else
            {
                // Nếu chưa mở -> khởi tạo mới, gắn MdiParent và hiển thị
                T childForm = new T();
                childForm.MdiParent = this;
                childForm.Show();
            }
        }

        // Phương thức public để Form con gọi khi cần bật/tắt ProgressBar của Form Cha
        public void SetLoadingState(bool isLoading, string message = "Sẵn sàng")
        {
            // Đảm bảo cập nhật an toàn trên UI Thread của Form Cha
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => SetLoadingState(isLoading, message)));
                return;
            }

            prgLoading.Visible = isLoading;
            lblStatus.Text = message;
        }

        private void mnuProduct_Click(object sender, EventArgs e)
        {
            OpenChildForm<frmProductCatalog>();
        }

        private void mnuImportExport_Click(object sender, EventArgs e)
        {
            // Có thể dùng chung frmProductCatalog hoặc mở Form nhập xuất tương tự
            OpenChildForm<frmProductCatalog>();
        }

        private void mnuRevenueReport_Click(object sender, EventArgs e)
        {
            OpenChildForm<frmAsyncReport>();
        }

        // Sắp xếp cửa sổ con MDI
        private void mnuCascade_Click(object sender, EventArgs e) => this.LayoutMdi(MdiLayout.Cascade);
        private void mnuTileHorizontal_Click(object sender, EventArgs e) => this.LayoutMdi(MdiLayout.TileHorizontal);
        private void mnuTileVertical_Click(object sender, EventArgs e) => this.LayoutMdi(MdiLayout.TileVertical);

        private void mnuLogout_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Đã đăng xuất tài khoản!", "Thông báo");
        }

        private void mnuExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {

        }
    }
}