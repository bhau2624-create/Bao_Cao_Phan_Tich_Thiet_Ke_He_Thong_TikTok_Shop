#nullable enable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace TH4_ERD_ModuleNhapLieu.Forms
{
    public sealed class FrmMenuChinh : Form
    {
        private readonly string _connStr;

        public FrmMenuChinh(string connStr)
        {
            _connStr = connStr;

            Text = "Menu Chính - Quản Lý Bán Hàng TikTok Shop";
            ClientSize = new Size(500, 560);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = Color.FromArgb(248, 250, 252);

            var pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 76,
                BackColor = Color.FromArgb(30, 41, 59)
            };
            pnlHeader.Controls.Add(new Label
            {
                Text = "QUẢN LÝ BÁN HÀNG TIKTOK SHOP",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(24, 24)
            });

            var tlpMenu = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 7,
                Padding = new Padding(48, 20, 48, 16)
            };
            for (int i = 0; i < 6; i++)
                tlpMenu.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            tlpMenu.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            Button CreateMenuButton(string text, Color bgColor, EventHandler onClick)
            {
                var btn = new Button
                {
                    Text = text,
                    Dock = DockStyle.Fill,
                    Margin = new Padding(0, 4, 0, 4),
                    Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                    BackColor = bgColor,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat
                };
                btn.FlatAppearance.BorderSize = 0;
                btn.Click += onClick;
                return btn;
            }

            var btnPhanCa = CreateMenuButton(
                "1. Phân ca & Chấm công",
                Color.FromArgb(15, 118, 110),
                (_, _) => MoForm(new FrmPhanCaChamCong(_connStr)));

            var btnDangKy = CreateMenuButton(
                "2. Đăng ký giờ làm",
                Color.FromArgb(30, 64, 175),
               (_, _) => MoForm(new FrmDangKyGioLam(_connStr, DateTime.Today)));

            var btnSanPham = CreateMenuButton(
                "3. Sản phẩm & Tồn kho",
                Color.FromArgb(14, 116, 144),
                (_, _) => MoForm(new FrmSanPhamDonHang(_connStr, initialTab: 0)));

            var btnDonHang = CreateMenuButton(
                "4. Đơn hàng TikTok Shop",
                Color.FromArgb(79, 70, 229),
                (_, _) => MoForm(new FrmSanPhamDonHang(_connStr, initialTab: 1)));

            var btnNhapKho = CreateMenuButton(
                "5. Phiếu nhập kho",
                Color.FromArgb(180, 83, 9),
                (_, _) => MoForm(new FrmNhapKhoChotCa(_connStr, initialTab: 0)));

            var btnChotCa = CreateMenuButton(
                "6. Phiếu chốt ca",
                Color.FromArgb(190, 24, 93),
                (_, _) => MoForm(new FrmNhapKhoChotCa(_connStr, initialTab: 1)));

            var pnlBottom = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 10, 0, 0) };
            var btnThoat = new Button
            {
                Text = "Thoát",
                Size = new Size(140, 38),
                Location = new Point(132, 8),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };
            btnThoat.Click += (_, _) => Close();
            pnlBottom.Controls.Add(btnThoat);

            tlpMenu.Controls.Add(btnPhanCa, 0, 0);
            tlpMenu.Controls.Add(btnDangKy, 0, 1);
            tlpMenu.Controls.Add(btnSanPham, 0, 2);
            tlpMenu.Controls.Add(btnDonHang, 0, 3);
            tlpMenu.Controls.Add(btnNhapKho, 0, 4);
            tlpMenu.Controls.Add(btnChotCa, 0, 5);
            tlpMenu.Controls.Add(pnlBottom, 0, 6);

            Controls.Add(tlpMenu);
            Controls.Add(pnlHeader);
        }

        private void MoForm(Form child)
        {
            Hide();
            using (child)
            {
                child.ShowDialog(this);
            }
            Show();
        }
    }
}