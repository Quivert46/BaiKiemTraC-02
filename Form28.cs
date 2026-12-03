using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using WinFormsApp28;

namespace WinFormApps28
{
    public partial class frmInventoryManager : Form
    {
        private BindingList<Product> productList = new BindingList<Product>();
        private BindingSource bindingSource = new BindingSource();
        private string currentImagePath = ""; // Lưu tạm đường dẫn ảnh đang chọn
        private int idCounter = 1;

        public frmInventoryManager()
        {
            InitializeComponent();
        }

        private void frmInventoryManager_Load(object sender, EventArgs e)
        {
            cboCategory.Items.AddRange(new string[] { "Điện tử", "Gia dụng", "Văn phòng phẩm", "Phụ kiện" });

            SetupDataGridView();

            // Dữ liệu mẫu ban đầu
            productList.Add(new Product { ProductId = GenerateNewId(), ProductName = "Bàn phím cơ", Category = "Phụ kiện", Price = 1200000, Quantity = 10, ImagePath = "" });
            productList.Add(new Product { ProductId = GenerateNewId(), ProductName = "Màn hình 24 inch", Category = "Điện tử", Price = 3500000, Quantity = 5, ImagePath = "" });

            SetupDataBinding();
            UpdateStatusStrip();
        }

        private void SetupDataGridView()
        {
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.MultiSelect = false;
            dgvProducts.ReadOnly = true;
            dgvProducts.AllowUserToAddRows = false;

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductId", HeaderText = "Mã SP", Width = 80 });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductName", HeaderText = "Tên sản phẩm", Width = 180 });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Category", HeaderText = "Danh mục", Width = 110 });

            DataGridViewTextBoxColumn colPrice = new DataGridViewTextBoxColumn { DataPropertyName = "Price", HeaderText = "Đơn giá", Width = 110 };
            colPrice.DefaultCellStyle.Format = "N0";
            colPrice.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvProducts.Columns.Add(colPrice);

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Quantity", HeaderText = "Số lượng", Width = 70 });

            // Cột hiển thị đường dẫn ảnh (không nạp ảnh trực tiếp vào lưới)
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ImagePath", HeaderText = "Đường dẫn ảnh", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
        }

        private void SetupDataBinding()
        {
            bindingSource.DataSource = productList;
            dgvProducts.DataSource = bindingSource;

            txtProductId.DataBindings.Add("Text", bindingSource, "ProductId", true, DataSourceUpdateMode.Never);
            txtProductName.DataBindings.Add("Text", bindingSource, "ProductName", true, DataSourceUpdateMode.Never);
            cboCategory.DataBindings.Add("SelectedItem", bindingSource, "Category", true, DataSourceUpdateMode.Never);
            txtPrice.DataBindings.Add("Text", bindingSource, "Price", true, DataSourceUpdateMode.Never);
            numQuantity.DataBindings.Add("Value", bindingSource, "Quantity", true, DataSourceUpdateMode.Never);

            // Sự kiện khi người dùng chọn dòng khác trên lưới -> tự động hiển thị ảnh tương ứng lên PictureBox
            bindingSource.CurrentChanged += BindingSource_CurrentChanged;
        }

        private void BindingSource_CurrentChanged(object sender, EventArgs e)
        {
            if (bindingSource.Current is Product currentProduct)
            {
                currentImagePath = currentProduct.ImagePath;
                LoadImageToPictureBox(currentImagePath);
            }
        }

        // 1. XỬ LÝ HÌNH ẢNH VỚI OPENFILEDIALOG
        private void btnChooseImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Chọn hình ảnh sản phẩm";
                ofd.Filter = "Image Files (*.jpg;*.png;*.bmp)|*.jpg;*.png;*.bmp";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    currentImagePath = ofd.FileName;
                    LoadImageToPictureBox(currentImagePath);
                }
            }
        }

        private void LoadImageToPictureBox(string path)
        {
            if (!string.IsNullOrEmpty(path) && File.Exists(path))
            {
                picProductImage.ImageLocation = path;
            }
            else
            {
                picProductImage.Image = null;
            }
        }

        // 2. XUẤT BÁO CÁO CSV (SAVEFILEDIALOG)
        private void ExportCsv_Click(object sender, EventArgs e)
        {
            if (productList.Count == 0)
            {
                MessageBox.Show("Danh sách kho đang trống, không có dữ liệu để xuất!", "Thông báo");
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Title = "Xuất báo cáo tồn kho (CSV)";
                sfd.Filter = "CSV File (*.csv)|*.csv";
                sfd.FileName = "BaoCaoKho_" + DateTime.Now.ToString("yyyyMMdd") + ".csv";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        List<string> lines = new List<string>();
                        // Dòng tiêu đề cột
                        lines.Add("MaSP,TenSP,DanhMuc,DonGia,SoLuong,DuongDanAnh");

                        // Duyệt qua danh sách và nối các thuộc tính bằng dấu phẩy
                        foreach (var p in productList)
                        {
                            // Thay thế dấu phẩy trong tên (nếu có) để tránh lệch cột CSV
                            string safeName = p.ProductName.Replace(",", " ");
                            lines.Add($"{p.ProductId},{safeName},{p.Category},{p.Price},{p.Quantity},{p.ImagePath}");
                        }

                        // Ghi toàn bộ ra file với bảng mã UTF8 (có BOM để Excel đọc không lỗi tiếng Việt)
                        File.WriteAllLines(sfd.FileName, lines, new UTF8Encoding(true));
                        MessageBox.Show("Xuất file báo cáo CSV thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi xuất file: " + ex.Message, "Lỗi");
                    }
                }
            }
        }

        // 3. ĐỌC DỮ LIỆU TỪ FILE CSV (OPENFILEDIALOG)
        private void ImportCsv_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Chọn file dữ liệu CSV để nhập kho";
                ofd.Filter = "CSV File (*.csv)|*.csv";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string[] lines = File.ReadAllLines(ofd.FileName, Encoding.UTF8);
                        if (lines.Length <= 1)
                        {
                            MessageBox.Show("File CSV không có dữ liệu!", "Cảnh báo");
                            return;
                        }

                        productList.Clear(); // Xóa danh sách cũ trước khi nạp mới

                        // Bỏ qua dòng đầu tiên (i = 0 là dòng tiêu đề)
                        for (int i = 1; i < lines.Length; i++)
                        {
                            if (string.IsNullOrWhiteSpace(lines[i])) continue;

                            string[] parts = lines[i].Split(',');
                            if (parts.Length >= 5)
                            {
                                Product p = new Product
                                {
                                    ProductId = parts[0].Trim(),
                                    ProductName = parts[1].Trim(),
                                    Category = parts[2].Trim(),
                                    Price = decimal.Parse(parts[3].Trim()),
                                    Quantity = int.Parse(parts[4].Trim()),
                                    ImagePath = parts.Length >= 6 ? parts[5].Trim() : ""
                                };
                                productList.Add(p);
                            }
                        }

                        UpdateStatusStrip();
                        MessageBox.Show($"Đã nhập thành công {productList.Count} sản phẩm từ file CSV!", "Thông báo");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi định dạng file CSV: " + ex.Message, "Lỗi");
                    }
                }
            }
        }

        // 4. CÁC NÚT THÊM / SỬA / XÓA / LÀM MỚI
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateBasicInput()) return;

            Product newProduct = new Product
            {
                ProductId = GenerateNewId(),
                ProductName = txtProductName.Text.Trim(),
                Category = cboCategory.SelectedItem.ToString(),
                Price = decimal.Parse(txtPrice.Text),
                Quantity = (int)numQuantity.Value,
                ImagePath = currentImagePath
            };

            productList.Add(newProduct);
            bindingSource.Position = productList.IndexOf(newProduct);
            UpdateStatusStrip();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (bindingSource.Current is Product currentProduct)
            {
                if (!ValidateBasicInput()) return;

                currentProduct.ProductName = txtProductName.Text.Trim();
                currentProduct.Category = cboCategory.SelectedItem.ToString();
                currentProduct.Price = decimal.Parse(txtPrice.Text);
                currentProduct.Quantity = (int)numQuantity.Value;
                currentProduct.ImagePath = currentImagePath;

                bindingSource.ResetCurrentItem();
                UpdateStatusStrip();
                MessageBox.Show("Cập nhật sản phẩm thành công!", "Thông báo");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (bindingSource.Current is Product currentProduct)
            {
                DialogResult ans = MessageBox.Show($"Xóa sản phẩm '{currentProduct.ProductName}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (ans == DialogResult.Yes)
                {
                    bindingSource.RemoveCurrent();
                    UpdateStatusStrip();
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            dgvProducts.ClearSelection();
            txtProductId.Text = "(Tự động tạo)";
            txtProductName.Clear();
            cboCategory.SelectedIndex = -1;
            txtPrice.Clear();
            numQuantity.Value = 0;
            currentImagePath = "";
            picProductImage.Image = null;
        }

        private bool ValidateBasicInput()
        {
            if (string.IsNullOrWhiteSpace(txtProductName.Text) || cboCategory.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng nhập tên sản phẩm và chọn danh mục!", "Cảnh báo");
                return false;
            }
            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Đơn giá không hợp lệ!", "Cảnh báo");
                return false;
            }
            return true;
        }

        // 5. CẬP NHẬT STATUS STRIP & ĐỒNG HỒ THỜI GIAN THỰC
        private void UpdateStatusStrip()
        {
            int totalQty = productList.Sum(p => p.Quantity);
            decimal totalVal = productList.Sum(p => p.Price * p.Quantity);

            lblTotalItems.Text = $"Tổng số lượng SP: {totalQty:N0}";
            lblTotalValue.Text = $"Tổng giá trị kho: {totalVal:N0} VNĐ";
        }

        private void timerClock_Tick(object sender, EventArgs e)
        {
            lblCurrentTime.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        // 6. XÁC NHẬN KHI THOÁT CHƯƠNG TRÌNH
        private void Exit_Click(object sender, EventArgs e)
        {
            this.Close(); // Gọi lệnh đóng Form -> Tự động kích hoạt sự kiện FormClosing bên dưới
        }

        private void frmInventoryManager_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn thoát phần mềm không?",
                "Xác nhận thoát",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.No)
            {
                e.Cancel = true; // Hủy lệnh đóng Form nếu người dùng chọn No
            }
        }

        private string GenerateNewId()
        {
            return "SP" + (idCounter++).ToString("D3");
        }
    }
}