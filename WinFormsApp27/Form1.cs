using System;
using System.ComponentModel;
using System.Windows.Forms;
using WinFormsApp27;

namespace WinFormApps27
{
    public partial class frmDeviceManager : Form
    {
        // Danh sách dữ liệu có khả năng tự động thông báo thay đổi lên giao diện
        private BindingList<Device> deviceList = new BindingList<Device>();
        // Cầu nối trung gian thực hiện Data Binding 2 chiều
        private BindingSource bindingSource = new BindingSource();

        // Biến đếm để tự động sinh mã thiết bị (TB001, TB002...)
        private int idCounter = 1;

        public frmDeviceManager()
        {
            InitializeComponent();
        }

        private void frmDeviceManager_Load(object sender, EventArgs e)
        {
            // 1. Nạp danh mục cho ComboBox
            cboCategory.Items.AddRange(new string[] { "Điện thoại", "Laptop", "Máy tính bảng", "Phụ kiện" });

            // 2. Cấu hình DataGridView chuẩn chuyên nghiệp bằng code
            SetupDataGridView();

            // 3. Khởi tạo vài dữ liệu mẫu để dễ quan sát khi chạy
            deviceList.Add(new Device { DeviceId = GenerateNewId(), DeviceName = "iPhone 15 Pro", Category = "Điện thoại", Price = 28000000, Quantity = 15 });
            deviceList.Add(new Device { DeviceId = GenerateNewId(), DeviceName = "MacBook Air M2", Category = "Laptop", Price = 24500000, Quantity = 8 });

            // 4. Thiết lập Data Binding 2 chiều
            SetupDataBinding();
        }

        private void SetupDataGridView()
        {
            // Tắt tự động sinh cột
            dgvDevices.AutoGenerateColumns = false;
            // Cấu hình chọn nguyên dòng và cấm sửa trực tiếp trên lưới
            dgvDevices.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDevices.MultiSelect = false;
            dgvDevices.ReadOnly = true;
            dgvDevices.AllowUserToAddRows = false;

            // Thêm các cột thủ công và ánh xạ với thuộc tính của lớp Device (DataPropertyName)
            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "DeviceId",
                HeaderText = "Mã TB",
                Width = 90
            });

            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "DeviceName",
                HeaderText = "Tên thiết bị",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill // Tự giãn lấp đầy khoảng trống
            });

            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Category",
                HeaderText = "Loại thiết bị",
                Width = 130
            });

            // Cột đơn giá có định dạng tiền tệ (N0: phân cách hàng nghìn)
            DataGridViewTextBoxColumn colPrice = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Price",
                HeaderText = "Đơn giá (VNĐ)",
                Width = 130
            };
            colPrice.DefaultCellStyle.Format = "N0";
            colPrice.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvDevices.Columns.Add(colPrice);

            DataGridViewTextBoxColumn colQty = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Quantity",
                HeaderText = "Tồn kho",
                Width = 80
            };
            colQty.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDevices.Columns.Add(colQty);
        }

        private void SetupDataBinding()
        {
            // Gắn BindingList vào BindingSource, sau đó gắn vào DataGridView
            bindingSource.DataSource = deviceList;
            dgvDevices.DataSource = bindingSource;

            // Ràng buộc 2 chiều từ BindingSource lên từng Control nhập liệu

            /* Tham số cuối (DataSourceUpdateMode.Never) để tránh việc vừa gõ chữ trên ô nhập liệu 
            đã làm thay đổi ngay dòng đang chọn trên Grid trước khi bấm nút Cập nhật.*/
            txtDeviceId.DataBindings.Add("Text", bindingSource, "DeviceId", true, DataSourceUpdateMode.Never);
            txtDeviceName.DataBindings.Add("Text", bindingSource, "DeviceName", true, DataSourceUpdateMode.Never);
            cboCategory.DataBindings.Add("SelectedItem", bindingSource, "Category", true, DataSourceUpdateMode.Never);
            txtPrice.DataBindings.Add("Text", bindingSource, "Price", true, DataSourceUpdateMode.Never);
            numQuantity.DataBindings.Add("Value", bindingSource, "Quantity", true, DataSourceUpdateMode.Never);
        }

        // Hàm kiểm tra dữ liệu đầu vào bằng ErrorProvider
        private bool ValidateInput()
        {
            bool isValid = true;
            errorProvider1.Clear(); // Xóa các cảnh báo cũ

            // 1. Kiểm tra tên thiết bị
            if (string.IsNullOrWhiteSpace(txtDeviceName.Text))
            {
                errorProvider1.SetError(txtDeviceName, "Tên thiết bị không được để trống!");
                isValid = false;
            }

            // 2. Kiểm tra loại thiết bị
            if (cboCategory.SelectedIndex == -1)
            {
                errorProvider1.SetError(cboCategory, "Vui lòng chọn loại thiết bị!");
                isValid = false;
            }

            // 3. Kiểm tra đơn giá
            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0)
            {
                errorProvider1.SetError(txtPrice, "Đơn giá phải là số hợp lệ và lớn hơn hoặc bằng 0!");
                isValid = false;
            }

            return isValid;
        }

        // Nút THÊM MỚI
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            Device newDevice = new Device
            {
                DeviceId = GenerateNewId(),
                DeviceName = txtDeviceName.Text.Trim(),
                Category = cboCategory.SelectedItem.ToString(),
                Price = decimal.Parse(txtPrice.Text),
                Quantity = (int)numQuantity.Value
            };

            // Thêm vào BindingList -> DataGridView tự động cập nhật ngay lập tức
            deviceList.Add(newDevice);

            // Di chuyển con trỏ chọn tới dòng vừa thêm
            bindingSource.Position = deviceList.IndexOf(newDevice);
            MessageBox.Show("Thêm thiết bị thành công!", "Thông báo");
        }

        // Nút CẬP NHẬT
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (bindingSource.Current == null) return;
            if (!ValidateInput()) return;

            // Lấy đối tượng đang được chọn thông qua BindingSource
            Device currentDevice = (Device)bindingSource.Current;

            // Cập nhật giá trị mới từ các ô nhập liệu vào đối tượng
            currentDevice.DeviceName = txtDeviceName.Text.Trim();
            currentDevice.Category = cboCategory.SelectedItem.ToString();
            currentDevice.Price = decimal.Parse(txtPrice.Text);
            currentDevice.Quantity = (int)numQuantity.Value;

            // Yêu cầu BindingSource làm mới lại dòng hiện tại trên DataGridView
            bindingSource.ResetCurrentItem();
            MessageBox.Show("Cập nhật thông tin thành công!", "Thông báo");
        }

        // Nút XÓA
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (bindingSource.Current == null) return;

            Device currentDevice = (Device)bindingSource.Current;
            DialogResult result = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa thiết bị '{currentDevice.DeviceName}' không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Xóa trực tiếp qua BindingSource (tự động xóa trong BindingList và cập nhật Grid)
                bindingSource.RemoveCurrent();
                errorProvider1.Clear();
            }
        }

        // Nút LÀM MỚI / HỦY
        private void btnClear_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            dgvDevices.ClearSelection(); // Bỏ chọn dòng hiện tại trên Grid

            // Xóa trắng các ô nhập liệu để chuẩn bị nhập mới
            txtDeviceId.Text = "(Tự động tạo)";
            txtDeviceName.Clear();
            cboCategory.SelectedIndex = -1;
            txtPrice.Clear();
            numQuantity.Value = 0;
            txtDeviceName.Focus();
        }

        // Hàm hỗ trợ tạo mã tự động: TB001, TB002...
        private string GenerateNewId()
        {
            return "TB" + (idCounter++).ToString("D3");
        }
    }
}
