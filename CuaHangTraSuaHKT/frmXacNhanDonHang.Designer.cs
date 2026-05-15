namespace CuaHangTraSuaHKT
{
    partial class frmXacNhanDonHang
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Button btnDong;
        private System.Windows.Forms.Panel panelTab;
        private System.Windows.Forms.Button btnTabMoi;
        private System.Windows.Forms.Button btnTabDaXacNhan;
        private System.Windows.Forms.Button btnTabDaHuy;
        private System.Windows.Forms.Panel panelDanhSach;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.btnDong = new System.Windows.Forms.Button();
            this.panelTab = new System.Windows.Forms.Panel();
            this.btnTabMoi = new System.Windows.Forms.Button();
            this.btnTabDaXacNhan = new System.Windows.Forms.Button();
            this.btnTabDaHuy = new System.Windows.Forms.Button();
            this.panelDanhSach = new System.Windows.Forms.Panel();

            this.SuspendLayout();

            // Form
            this.Text = "Xác nhận gọi món";
            this.Size = new System.Drawing.Size(760, 580);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = System.Drawing.Color.White;
            this.Load += frmXacNhanDonHang_Load;

            // panelHeader
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Height = 46;
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(0, 102, 204);
            this.panelHeader.Controls.AddRange(new System.Windows.Forms.Control[] { lblTieuDe, btnDong });

            // lblTieuDe
            this.lblTieuDe.Text = "Xác nhận gọi món";
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 12, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.White;
            this.lblTieuDe.Location = new System.Drawing.Point(15, 11);
            this.lblTieuDe.AutoSize = true;

            // btnDong
            this.btnDong.Text = "✕";
            this.btnDong.Size = new System.Drawing.Size(42, 42);
            this.btnDong.Location = new System.Drawing.Point(710, 2);
            this.btnDong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDong.FlatAppearance.BorderSize = 0;
            this.btnDong.BackColor = System.Drawing.Color.FromArgb(0, 102, 204);
            this.btnDong.ForeColor = System.Drawing.Color.White;
            this.btnDong.Font = new System.Drawing.Font("Segoe UI", 13);
            this.btnDong.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDong.Click += btnDong_Click;

            // panelTab
            this.panelTab.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTab.Height = 48;
            this.panelTab.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.panelTab.Controls.AddRange(new System.Windows.Forms.Control[]
                { btnTabMoi, btnTabDaXacNhan, btnTabDaHuy });

            // btnTabMoi
            this.btnTabMoi.Text = "Chưa xác nhận (0)";
            this.btnTabMoi.Size = new System.Drawing.Size(185, 36);
            this.btnTabMoi.Location = new System.Drawing.Point(10, 6);
            this.btnTabMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTabMoi.FlatAppearance.BorderSize = 0;
            this.btnTabMoi.Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold);
            this.btnTabMoi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTabMoi.Click += btnTabMoi_Click;

            // btnTabDaXacNhan
            this.btnTabDaXacNhan.Text = "Đã xác nhận";
            this.btnTabDaXacNhan.Size = new System.Drawing.Size(140, 36);
            this.btnTabDaXacNhan.Location = new System.Drawing.Point(200, 6);
            this.btnTabDaXacNhan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTabDaXacNhan.FlatAppearance.BorderSize = 0;
            this.btnTabDaXacNhan.Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold);
            this.btnTabDaXacNhan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTabDaXacNhan.Click += btnTabDaXacNhan_Click;

            // btnTabDaHuy
            this.btnTabDaHuy.Text = "Đã hủy";
            this.btnTabDaHuy.Size = new System.Drawing.Size(110, 36);
            this.btnTabDaHuy.Location = new System.Drawing.Point(345, 6);
            this.btnTabDaHuy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTabDaHuy.FlatAppearance.BorderSize = 0;
            this.btnTabDaHuy.Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold);
            this.btnTabDaHuy.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTabDaHuy.Click += btnTabDaHuy_Click;

            // panelDanhSach
            this.panelDanhSach.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDanhSach.AutoScroll = true;
            this.panelDanhSach.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.panelDanhSach.Padding = new System.Windows.Forms.Padding(5);

            // Thêm vào Form (thứ tự ngược để Dock hoạt động đúng)
            this.Controls.Add(this.panelDanhSach);
            this.Controls.Add(this.panelTab);
            this.Controls.Add(this.panelHeader);

            this.ResumeLayout(false);
        }
    }
}