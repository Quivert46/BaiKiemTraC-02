namespace WinFormsApp29
{
    partial class frmAsyncReport
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.btnLoadReport = new System.Windows.Forms.Button();
            this.lblSyncStatus = new System.Windows.Forms.Label();
            this.dgvReport = new System.Windows.Forms.DataGridView();
            this.btnToggleSync = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
            this.SuspendLayout();
            // 
            // btnLoadReport
            // 
            this.btnLoadReport.Location = new System.Drawing.Point(15, 15);
            this.btnLoadReport.Name = "btnLoadReport";
            this.btnLoadReport.Size = new System.Drawing.Size(175, 32);
            this.btnLoadReport.TabIndex = 0;
            this.btnLoadReport.Text = "Tải Báo Cáo Doanh Thu";
            this.btnLoadReport.UseVisualStyleBackColor = true;
            this.btnLoadReport.Click += new System.EventHandler(this.btnLoadReport_Click);
            // 
            // btnToggleSync
            // 
            this.btnToggleSync.Location = new System.Drawing.Point(205, 15);
            this.btnToggleSync.Name = "btnToggleSync";
            this.btnToggleSync.Size = new System.Drawing.Size(165, 32);
            this.btnToggleSync.TabIndex = 1;
            this.btnToggleSync.Text = "Dừng đồng bộ ngầm";
            this.btnToggleSync.UseVisualStyleBackColor = true;
            this.btnToggleSync.Click += new System.EventHandler(this.btnToggleSync_Click);
            // 
            // lblSyncStatus
            // 
            this.lblSyncStatus.AutoSize = true;
            this.lblSyncStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblSyncStatus.Location = new System.Drawing.Point(15, 58);
            this.lblSyncStatus.Name = "lblSyncStatus";
            this.lblSyncStatus.Size = new System.Drawing.Size(215, 13);
            this.lblSyncStatus.TabIndex = 2;
            this.lblSyncStatus.Text = "Trạng thái đồng bộ: Đang khởi tạo...";
            // 
            // dgvReport
            // 
            this.dgvReport.AllowUserToAddRows = false;
            this.dgvReport.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReport.Location = new System.Drawing.Point(15, 82);
            this.dgvReport.Name = "dgvReport";
            this.dgvReport.ReadOnly = true;
            this.dgvReport.Size = new System.Drawing.Size(550, 240);
            this.dgvReport.TabIndex = 3;
            // 
            // frmAsyncReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(580, 338);
            this.Controls.Add(this.dgvReport);
            this.Controls.Add(this.lblSyncStatus);
            this.Controls.Add(this.btnToggleSync);
            this.Controls.Add(this.btnLoadReport);
            this.Name = "frmAsyncReport";
            this.Text = "Báo cáo Thống kê & Đồng bộ Real-time";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmAsyncReport_FormClosing);
            this.Load += new System.EventHandler(this.frmAsyncReport_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button btnLoadReport;
        private System.Windows.Forms.Label lblSyncStatus;
        private System.Windows.Forms.DataGridView dgvReport;
        private System.Windows.Forms.Button btnToggleSync;
    }
}