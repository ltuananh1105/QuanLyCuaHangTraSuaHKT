using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using BUS;
using DTO;

namespace CuaHangTraSuaHKT
{
    public partial class frmXacNhanDonHang : Form
    {
        DonBUS busDon = new DonBUS();
        string tabHienTai = "Mới"; // Trạng thái mặc định khớp với DB

        public frmXacNhanDonHang()
        {
            InitializeComponent();
        }

        private void frmXacNhanDonHang_Load(object sender, EventArgs e)
        {
            CapNhatTabStyle();
            TaiDuLieu();
        }

        // -------------------------------------------------------
        // Load dữ liệu theo tab đang chọn
        // -------------------------------------------------------
        private void TaiDuLieu()
        {
            try
            {
                List<DonDTO> danhSach = busDon.LayDonTheoTrangThai(tabHienTai);
                HienThiDanhSachDon(danhSach);
                CapNhatSoBadge();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CapNhatSoBadge()
        {
            int so = busDon.DemDonHangMoi();
            btnTabMoi.Text = $"Chưa xác nhận ({so})";
        }

        // -------------------------------------------------------
        // Vẽ danh sách đơn hàng dạng card
        // -------------------------------------------------------
        private void HienThiDanhSachDon(List<DonDTO> danhSach)
        {
            panelDanhSach.Controls.Clear();

            if (danhSach == null || danhSach.Count == 0)
            {
                Label lblTrong = new Label
                {
                    Text = "Không có đơn hàng nào",
                    Font = new Font("Segoe UI", 11, FontStyle.Italic),
                    ForeColor = Color.Gray,
                    AutoSize = false,
                    Size = new Size(panelDanhSach.Width - 20, 50),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Location = new Point(0, 40)
                };
                panelDanhSach.Controls.Add(lblTrong);
                return;
            }

            int y = 10;
            foreach (var don in danhSach)
            {
                Panel card = TaoCardDonHang(don);
                card.Location = new Point(10, y);
                panelDanhSach.Controls.Add(card);
                y += card.Height + 12;
            }
        }

        private Panel TaoCardDonHang(DonDTO don)
        {
            int cardWidth = panelDanhSach.Width > 100 ? panelDanhSach.Width - 30 : 680;

            Panel card = new Panel
            {
                Width = cardWidth,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
            };

            // ---- Header ----
            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 36,
                BackColor = Color.FromArgb(245, 247, 250),
                Padding = new Padding(10, 0, 10, 0)
            };

            Label lblBan = new Label
            {
                Text = $"🪑  {don.TenBan ?? "Không rõ bàn"}",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 30, 30),
                Location = new Point(10, 8),
                AutoSize = true
            };

            Label lblThoiGian = new Label
            {
                Text = $"⏱  {don.ThoiGianHienThi}",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray,
                Location = new Point(200, 9),
                AutoSize = true
            };

            Label lblTong = new Label
            {
                Text = $"{don.TongTien:#,##0} đ",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 102, 204),
                AutoSize = true
            };
            lblTong.Location = new Point(cardWidth - lblTong.PreferredWidth - 15, 9);

            header.Controls.AddRange(new Control[] { lblBan, lblThoiGian, lblTong });
            card.Controls.Add(header);

            // ---- Danh sách món ----
            int yMon = header.Height + 6;
            foreach (var ct in don.ChiTiet)
            {
                Label lblMon = new Label
                {
                    Text = $"  {ct.SoLuong} ×  {ct.TenSP}",
                    Font = new Font("Segoe UI", 9.5f),
                    ForeColor = Color.FromArgb(50, 50, 50),
                    Location = new Point(10, yMon),
                    AutoSize = true
                };

                Label lblGia = new Label
                {
                    Text = $"{ct.Gia * ct.SoLuong:#,##0}",
                    Font = new Font("Segoe UI", 9.5f),
                    ForeColor = Color.FromArgb(100, 100, 100),
                    AutoSize = true
                };
                lblGia.Location = new Point(cardWidth - lblGia.PreferredWidth - 15, yMon);

                card.Controls.AddRange(new Control[] { lblMon, lblGia });
                yMon += 26;
            }

            // ---- Nút bấm (chỉ hiện ở tab "Mới") ----
            int btnY = yMon + 8;
            if (tabHienTai == "Mới")
            {
                Button btnHuy = new Button
                {
                    Text = "✕  Hủy",
                    Size = new Size(90, 32),
                    Location = new Point(cardWidth - 210, btnY),
                    BackColor = Color.White,
                    ForeColor = Color.FromArgb(180, 50, 50),
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    Tag = don.MaDon,
                    Cursor = Cursors.Hand
                };
                btnHuy.FlatAppearance.BorderColor = Color.FromArgb(180, 50, 50);
                btnHuy.FlatAppearance.BorderSize = 1;
                btnHuy.Click += BtnHuy_Click;

                Button btnXacNhan = new Button
                {
                    Text = "✔  Xác nhận và Báo bếp",
                    Size = new Size(185, 32),
                    Location = new Point(cardWidth - 112, btnY),
                    BackColor = Color.FromArgb(0, 102, 204),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    Tag = don.MaDon,
                    Cursor = Cursors.Hand
                };
                btnXacNhan.FlatAppearance.BorderSize = 0;
                btnXacNhan.Click += BtnXacNhan_Click;

                card.Controls.AddRange(new Control[] { btnHuy, btnXacNhan });
            }

            card.Height = btnY + (tabHienTai == "Mới" ? 44 : 10);
            return card;
        }

        // -------------------------------------------------------
        // Xác nhận đơn
        // -------------------------------------------------------
        private void BtnXacNhan_Click(object sender, EventArgs e)
        {
            int maDon = (int)((Button)sender).Tag;
            if (busDon.XacNhanDonHang(maDon))
            {
                MessageBox.Show("Đã xác nhận và báo bếp!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDuLieu();
            }
            else
            {
                MessageBox.Show("Xác nhận thất bại, vui lòng thử lại.", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // -------------------------------------------------------
        // Hủy đơn
        // -------------------------------------------------------
        private void BtnHuy_Click(object sender, EventArgs e)
        {
            int maDon = (int)((Button)sender).Tag;
            if (MessageBox.Show("Bạn có chắc muốn hủy đơn này?", "Xác nhận hủy",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (busDon.HuyDon(maDon))
                    TaiDuLieu();
                else
                    MessageBox.Show("Hủy thất bại, vui lòng thử lại.", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // -------------------------------------------------------
        // Tab clicks
        // -------------------------------------------------------
        private void btnTabMoi_Click(object sender, EventArgs e)
        {
            tabHienTai = "Mới";
            CapNhatTabStyle();
            TaiDuLieu();
        }

        private void btnTabDaXacNhan_Click(object sender, EventArgs e)
        {
            tabHienTai = "Đang phục vụ";
            CapNhatTabStyle();
            TaiDuLieu();
        }

        private void btnTabDaHuy_Click(object sender, EventArgs e)
        {
            tabHienTai = "Hủy";
            CapNhatTabStyle();
            TaiDuLieu();
        }

        private void CapNhatTabStyle()
        {
            Color activeBack = Color.FromArgb(0, 102, 204);
            Color activeFore = Color.White;
            Color inactiveBack = Color.FromArgb(240, 242, 245);
            Color inactiveFore = Color.FromArgb(80, 80, 80);

            btnTabMoi.BackColor = tabHienTai == "Mới" ? activeBack : inactiveBack;
            btnTabMoi.ForeColor = tabHienTai == "Mới" ? activeFore : inactiveFore;
            btnTabDaXacNhan.BackColor = tabHienTai == "Đang phục vụ" ? activeBack : inactiveBack;
            btnTabDaXacNhan.ForeColor = tabHienTai == "Đang phục vụ" ? activeFore : inactiveFore;
            btnTabDaHuy.BackColor = tabHienTai == "Hủy" ? activeBack : inactiveBack;
            btnTabDaHuy.ForeColor = tabHienTai == "Hủy" ? activeFore : inactiveFore;
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void panelHeader_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}