using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinFormsApp29;

namespace WinFormsApp29
{
    public partial class frmAsyncReport : Form
    {
        public class RevenueItem
        {
            public string ThoiGian { get; set; }
            public string NoiDung { get; set; }
            public string DoanhThu { get; set; }
        }

        private BindingList<RevenueItem> reportData = new BindingList<RevenueItem>();

        // Token dùng để dừng tiến trình chạy ngầm an toàn khi đóng Form
        private CancellationTokenSource ctsSync;
        private bool isSyncRunning = false;

        public frmAsyncReport()
        {
            InitializeComponent();
        }

        private void frmAsyncReport_Load(object sender, EventArgs e)
        {
            dgvReport.DataSource = reportData;
            // Tự động kích hoạt luồng đồng bộ thời gian thực khi mở Form
            StartRealtimeSync();
        }

        // =========================================================================
        // SCENARIO B: TẢI DỮ LIỆU BẤT ĐỒNG BỘ (ASYNC / AWAIT + TASK.RUN)
        // =========================================================================
        private async void btnLoadReport_Click(object sender, EventArgs e)
        {
            // Khóa nút bấm tránh người dùng click liên tục
            btnLoadReport.Enabled = false;

            // Gọi Form Cha (frmMain) để bật ProgressBar
            frmMain parentForm = this.MdiParent as frmMain;
            parentForm?.SetLoadingState(true, "Đang tổng hợp dữ liệu doanh thu từ máy chủ...");

            try
            {
                // Đẩy tác vụ tính toán nặng xuống Thread phụ bằng Task.Run và chờ kết quả bằng await
                // Trong 4 giây này, UI Thread hoàn toàn tự do, bạn có thể kéo Form hoặc mở Form Sản phẩm bình thường
                List<RevenueItem> heavyResult = await Task.Run(() => SimulateHeavyCalculation());

                // Sau khi await xong, ngữ cảnh tự động quay về UI Thread -> Gán dữ liệu an toàn
                reportData.Clear();
                foreach (var item in heavyResult)
                {
                    reportData.Add(item);
                }

                MessageBox.Show("Tải báo cáo doanh thu hoàn tất!", "Thông báo");
            }
            finally
            {
                // Tắt ProgressBar trên Form Cha và mở lại nút bấm
                parentForm?.SetLoadingState(false, "Sẵn sàng");
                btnLoadReport.Enabled = true;
            }
        }

        // Hàm giả lập truy xuất CSDL / tính toán nặng mất 4 giây
        private List<RevenueItem> SimulateHeavyCalculation()
        {
            Thread.Sleep(4000); // Giả lập độ trễ 4 giây trên Thread phụ

            return new List<RevenueItem>
            {
                new RevenueItem { ThoiGian = "Quý 1 / 2026", NoiDung = "Tổng hợp quầy Thực phẩm", DoanhThu = "450,000,000 VNĐ" },
                new RevenueItem { ThoiGian = "Quý 2 / 2026", NoiDung = "Tổng hợp quầy Gia dụng", DoanhThu = "320,500,000 VNĐ" },
                new RevenueItem { ThoiGian = "Quý 3 / 2026", NoiDung = "Tổng hợp quầy Điện máy", DoanhThu = "610,000,000 VNĐ" }
            };
        }

        // =========================================================================
        // SCENARIO C: CẬP NHẬT UI AN TOÀN TỪ BACKGROUND THREAD (THIS.INVOKE)
        // =========================================================================
        private void StartRealtimeSync()
        {
            if (isSyncRunning) return;

            ctsSync = new CancellationTokenSource();
            CancellationToken token = ctsSync.Token;
            isSyncRunning = true;
            btnToggleSync.Text = "Dừng đồng bộ ngầm";

            // Khởi chạy một Background Task chạy lặp định kỳ mỗi 2 giây
            Task.Run(async () =>
            {
                Random rnd = new Random();
                int orderCount = 100;

                while (!token.IsCancellationRequested)
                {
                    await Task.Delay(2000, token); // Nghỉ 2 giây giữa mỗi lần quét

                    // Giả lập có đơn hàng mới phát sinh từ máy thu ngân
                    orderCount++;
                    decimal newAmount = rnd.Next(50, 500) * 1000;
                    string timeNow = DateTime.Now.ToString("HH:mm:ss");

                    // QUY TẮC THREAD SAFETY:
                    // Đang ở Thread phụ nên CẤM gán trực tiếp lblSyncStatus.Text hoặc reportData.Add()
                    // Phải kiểm tra InvokeRequired và dùng this.Invoke() để đẩy việc cập nhật về UI Thread
                    if (!this.IsDisposed && this.InvokeRequired)
                    {
                        this.Invoke(new Action(() =>
                        {
                            lblSyncStatus.Text = $"Đồng bộ lúc {timeNow}: Đã ghi nhận đơn #{orderCount} (+{newAmount:N0} VNĐ)";

                            // Chèn đơn hàng mới lên đầu DataGridView
                            reportData.Insert(0, new RevenueItem
                            {
                                ThoiGian = timeNow,
                                NoiDung = $"[Real-time] Hóa đơn bán lẻ #{orderCount}",
                                DoanhThu = $"{newAmount:N0} VNĐ"
                            });
                        }));
                    }
                }
            }, token);
        }

        private void StopRealtimeSync()
        {
            if (!isSyncRunning) return;

            ctsSync?.Cancel();
            isSyncRunning = false;
            btnToggleSync.Text = "Bật đồng bộ ngầm";
            lblSyncStatus.Text = "Trạng thái đồng bộ: Đã tạm dừng.";
        }

        private void btnToggleSync_Click(object sender, EventArgs e)
        {
            if (isSyncRunning) StopRealtimeSync();
            else StartRealtimeSync();
        }

        // Hủy luồng chạy ngầm khi người dùng đóng Form con để tránh lỗi ObjectDisposedException
        private void frmAsyncReport_FormClosing(object sender, FormClosingEventArgs e)
        {
            StopRealtimeSync();
        }
    }
}