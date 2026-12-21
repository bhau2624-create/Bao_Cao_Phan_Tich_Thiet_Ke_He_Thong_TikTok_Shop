#nullable enable
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using Color = System.Drawing.Color;
using Control = System.Windows.Forms.Control;
using Font = System.Drawing.Font;
using Padding = System.Windows.Forms.Padding;
using Point = System.Drawing.Point;
using Size = System.Drawing.Size;

namespace TH4_ERD_ModuleNhapLieu.Forms
{
    public sealed class FrmNhapKhoChotCa : Form
    {
        private readonly string _connStr;
        private readonly string _maCaMacDinh;

        private TabControl tabMain = null!;
        private DataGridView dgvPhieuNhap = null!;
        private DataGridView dgvChotCa = null!;

        private TextBox txtMaPN = null!;
        private ComboBox cboNCC = null!;
        private ComboBox cboSPNhap = null!;
        private NumericUpDown numSLNhap = null!;
        private NumericUpDown numGiaNhap = null!;

        private TextBox txtMaChot = null!;
        private ComboBox cboCaChot = null!;
        private ComboBox cboNVGiao = null!;
        private TextBox txtNVNhan = null!;
        private NumericUpDown numQuyDau = null!;
        private NumericUpDown numThuTM = null!;
        private NumericUpDown numChiQuay = null!;
        private NumericUpDown numThucTe = null!;
        private Label lblChenhLech = null!;

        public FrmNhapKhoChotCa(string connStr, int initialTab = 0, string maCaMacDinh = "")
        {
            _connStr = connStr;
            _maCaMacDinh = maCaMacDinh;
            BuildUI();
            tabMain.SelectedIndex = Math.Clamp(initialTab, 0, 1);

            Load += (_, _) =>
            {
                TaiDanhMucNhap();
                TaiPhieuNhap();
                TaiDanhMucChotCa();
                TaiPhieuChotCa();
            };
        }

        private void BuildUI()
        {
            Text = "Nhập kho & Chốt ca - TikTok Shop";
            ClientSize = new Size(1240, 640);
            StartPosition = FormStartPosition.CenterScreen;

            tabMain = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.5f) };
            var tabPN = new TabPage("5. Phiếu nhập kho");
            var tabCC = new TabPage("6. Phiếu chốt ca");

            BuildTabNhapKho(tabPN);
            BuildTabChotCa(tabCC);

            tabMain.TabPages.AddRange(new[] { tabPN, tabCC });
            Controls.Add(tabMain);
        }

        private void BuildTabNhapKho(TabPage page)
        {
            var tlp = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 330F));
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            var pnlLeft = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(12) };
            int y = 10;
            void AddCtrl(string lbl, Control c)
            {
                pnlLeft.Controls.Add(new Label { Text = lbl, Location = new Point(10, y), Size = new Size(300, 20) });
                c.Location = new Point(10, y + 22); c.Size = new Size(300, 28);
                pnlLeft.Controls.Add(c); y += 56;
            }

            txtMaPN = new TextBox { Text = $"PN{DateTime.Now:MMddHHmm}" };
            cboNCC = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            cboSPNhap = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            numSLNhap = new NumericUpDown { Minimum = 1, Maximum = 100000, Value = 10 };
            numGiaNhap = new NumericUpDown { Maximum = 1000000000, Increment = 10000, Value = 100000 };

            AddCtrl("Mã phiếu nhập", txtMaPN);
            AddCtrl("Nhà cung cấp", cboNCC);
            AddCtrl("Sản phẩm nhập", cboSPNhap);
            AddCtrl("Số lượng nhập", numSLNhap);
            AddCtrl("Đơn giá nhập", numGiaNhap);

            var btnLuu = new Button
            {
                Text = "Lưu phiếu nhập & Cộng kho",
                Location = new Point(10, y + 8),
                Size = new Size(300, 38),
                BackColor = Color.FromArgb(15, 118, 110),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnLuu.Click += (_, _) => LuuPhieuNhapTransaction();
            pnlLeft.Controls.Add(btnLuu);

            dgvPhieuNhap = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            tlp.Controls.Add(pnlLeft, 0, 0);
            tlp.Controls.Add(dgvPhieuNhap, 1, 0);
            page.Controls.Add(tlp);
        }

        private void BuildTabChotCa(TabPage page)
        {
            var tlp = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 340F));
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            var pnlLeft = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(12), AutoScroll = true };
            int y = 10;
            void AddCtrl(string lbl, Control c)
            {
                pnlLeft.Controls.Add(new Label { Text = lbl, Location = new Point(10, y), Size = new Size(300, 20) });
                c.Location = new Point(10, y + 22); c.Size = new Size(300, 26);
                pnlLeft.Controls.Add(c); y += 50;
            }

            txtMaChot = new TextBox { Text = $"CC{DateTime.Now:MMddHHmm}" };
            cboCaChot = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            cboNVGiao = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            txtNVNhan = new TextBox { Text = NhanVienMacDinh() };
            numQuyDau = new NumericUpDown { Maximum = 1000000000, Increment = 50000, Value = 500000 };
            numThuTM = new NumericUpDown { Maximum = 1000000000, Increment = 50000, Value = 1500000 };
            numChiQuay = new NumericUpDown { Maximum = 1000000000, Increment = 50000, Value = 200000 };
            numThucTe = new NumericUpDown { Maximum = 1000000000, Increment = 50000, Value = 1800000 };

            void Recalc()
            {
                decimal lyThuyet = numQuyDau.Value + numThuTM.Value - numChiQuay.Value;
                decimal lech = numThucTe.Value - lyThuyet;
                lblChenhLech.Text = $"Lý thuyết: {lyThuyet:N0}đ | Chênh lệch: {lech:N0}đ";
                lblChenhLech.ForeColor = lech == 0 ? Color.DarkGreen : Color.Firebrick;
            }

            numQuyDau.ValueChanged += (_, _) => Recalc();
            numThuTM.ValueChanged += (_, _) => Recalc();
            numChiQuay.ValueChanged += (_, _) => Recalc();
            numThucTe.ValueChanged += (_, _) => Recalc();

            AddCtrl("Mã chốt ca", txtMaChot);
            AddCtrl("Ca làm việc", cboCaChot);
            AddCtrl("Nhân viên giao", cboNVGiao);
            AddCtrl("Nhân viên nhận", txtNVNhan);
            AddCtrl("Quỹ đầu ca", numQuyDau);
            AddCtrl("Thu tiền mặt", numThuTM);
            AddCtrl("Chi tại quầy", numChiQuay);
            AddCtrl("Tiền mặt thực tế", numThucTe);

            lblChenhLech = new Label { Location = new Point(10, y), Size = new Size(300, 24), Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            pnlLeft.Controls.Add(lblChenhLech);
            Recalc();

            var btnLuuCC = new Button
            {
                Text = "Lưu phiếu chốt ca",
                Location = new Point(10, y + 30),
                Size = new Size(300, 38),
                BackColor = Color.FromArgb(30, 64, 175),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnLuuCC.Click += (_, _) => LuuPhieuChotCa();
            pnlLeft.Controls.Add(btnLuuCC);

            dgvChotCa = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            tlp.Controls.Add(pnlLeft, 0, 0);
            tlp.Controls.Add(dgvChotCa, 1, 0);
            page.Controls.Add(tlp);
        }

        private static string NhanVienMacDinh() => "Trần Văn Bình";

        private void TaiDanhMucNhap()
        {
            using var conn = new SqlConnection(_connStr);
            var dtNCC = new DataTable();
            new SqlDataAdapter("SELECT MaNCC, MaNCC + ' - ' + TenNCC AS DisplayText FROM dbo.NhaCungCap ORDER BY MaNCC", conn).Fill(dtNCC);
            cboNCC.DataSource = dtNCC; cboNCC.DisplayMember = "DisplayText"; cboNCC.ValueMember = "MaNCC";

            var dtSP = new DataTable();
            new SqlDataAdapter("SELECT MaSP, MaSP + ' - ' + TenSP AS DisplayText FROM dbo.SanPham ORDER BY MaSP", conn).Fill(dtSP);
            cboSPNhap.DataSource = dtSP; cboSPNhap.DisplayMember = "DisplayText"; cboSPNhap.ValueMember = "MaSP";
        }

        private void TaiPhieuNhap()
        {
            using var conn = new SqlConnection(_connStr);
            const string sql = @"
                SELECT pn.MaPN, pn.NgayNhap, ncc.TenNCC, pn.TongTienNhap, pn.DaThanhToan, pn.ConNo, pn.GhiChu
                FROM dbo.PhieuNhap pn
                INNER JOIN dbo.NhaCungCap ncc ON pn.MaNCC = ncc.MaNCC
                ORDER BY pn.NgayNhap DESC;";
            var dt = new DataTable();
            new SqlDataAdapter(sql, conn).Fill(dt);
            dgvPhieuNhap.DataSource = dt;
        }

        private void LuuPhieuNhapTransaction()
        {
            string maPN = txtMaPN.Text.Trim();
            string maNCC = cboNCC.SelectedValue?.ToString() ?? "";
            string maSP = cboSPNhap.SelectedValue?.ToString() ?? "";
            int sl = (int)numSLNhap.Value;
            decimal gia = numGiaNhap.Value;
            decimal tong = sl * gia;

            using var conn = new SqlConnection(_connStr);
            conn.Open();
            using var tx = conn.BeginTransaction();
            try
            {
                using (var cmdPN = new SqlCommand(@"
                    INSERT INTO dbo.PhieuNhap (MaPN, NgayNhap, MaNV, MaNCC, TongTienNhap, DaThanhToan, ConNo, GhiChu)
                    VALUES (@MaPN, GETDATE(), 'NV001', @MaNCC, @Tong, @Tong, 0, N'Nhập kho WinForms');", conn, tx))
                {
                    cmdPN.Parameters.Add("@MaPN", SqlDbType.VarChar, 20).Value = maPN;
                    cmdPN.Parameters.Add("@MaNCC", SqlDbType.VarChar, 20).Value = maNCC;
                    cmdPN.Parameters.Add("@Tong", SqlDbType.Decimal).Value = tong;
                    cmdPN.ExecuteNonQuery();
                }

                using (var cmdCT = new SqlCommand(@"
                    INSERT INTO dbo.ChiTietPhieuNhap (MaPN, MaSP, SoLuongNhap, DonGiaNhap, ThanhTien)
                    VALUES (@MaPN, @MaSP, @SL, @Gia, @Tong);", conn, tx))
                {
                    cmdCT.Parameters.Add("@MaPN", SqlDbType.VarChar, 20).Value = maPN;
                    cmdCT.Parameters.Add("@MaSP", SqlDbType.VarChar, 20).Value = maSP;
                    cmdCT.Parameters.Add("@SL", SqlDbType.Int).Value = sl;
                    cmdCT.Parameters.Add("@Gia", SqlDbType.Decimal).Value = gia;
                    cmdCT.Parameters.Add("@Tong", SqlDbType.Decimal).Value = tong;
                    cmdCT.ExecuteNonQuery();
                }

                using (var cmdKho = new SqlCommand(
                    "UPDATE dbo.SanPham SET SoLuongTon = SoLuongTon + @SL, GiaNhap = @Gia WHERE MaSP = @MaSP;", conn, tx))
                {
                    cmdKho.Parameters.Add("@SL", SqlDbType.Int).Value = sl;
                    cmdKho.Parameters.Add("@Gia", SqlDbType.Decimal).Value = gia;
                    cmdKho.Parameters.Add("@MaSP", SqlDbType.VarChar, 20).Value = maSP;
                    cmdKho.ExecuteNonQuery();
                }

                tx.Commit();
                txtMaPN.Text = $"PN{DateTime.Now:MMddHHmmss}";
                TaiPhieuNhap();
                MessageBox.Show("Đã lưu phiếu nhập và cộng tồn kho.", "Hoàn tất");
            }
            catch (Exception ex)
            {
                tx.Rollback();
                MessageBox.Show($"Lỗi nhập kho: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TaiDanhMucChotCa()
        {
            using var conn = new SqlConnection(_connStr);
            var dtCa = new DataTable();
            new SqlDataAdapter("SELECT MaCa, MaCa + ' - ' + TenCa AS DisplayText FROM dbo.CaLamViec ORDER BY MaCa", conn).Fill(dtCa);
            cboCaChot.DataSource = dtCa; cboCaChot.DisplayMember = "DisplayText"; cboCaChot.ValueMember = "MaCa";
            if (!string.IsNullOrWhiteSpace(_maCaMacDinh)) cboCaChot.SelectedValue = _maCaMacDinh;

            var dtNV = new DataTable();
            new SqlDataAdapter("SELECT MaNV, MaNV + ' - ' + HoTen AS DisplayText FROM dbo.NhanVien ORDER BY MaNV", conn).Fill(dtNV);
            cboNVGiao.DataSource = dtNV; cboNVGiao.DisplayMember = "DisplayText"; cboNVGiao.ValueMember = "MaNV";
        }

        private void TaiPhieuChotCa()
        {
            using var conn = new SqlConnection(_connStr);
            var dt = new DataTable();
            new SqlDataAdapter("SELECT MaChotCa, NgayChot, MaCa, MaNVGiao, TenNVNhan, QuyDauCa, ThuTienMat, ChiTaiQuay, TienMatLyThuyet, TienMatThucTe, ChenhLech, GhiChuChenhLech FROM dbo.PhieuChotCa ORDER BY NgayChot DESC;", conn).Fill(dt);
            dgvChotCa.DataSource = dt;
        }

        private void LuuPhieuChotCa()
        {
            decimal lyThuyet = numQuyDau.Value + numThuTM.Value - numChiQuay.Value;
            decimal lech = numThucTe.Value - lyThuyet;
            string ghiChu = lech == 0 ? "Khớp tiền" : (lech > 0 ? "Thừa tiền" : "Thiếu tiền");

            const string sql = @"
                INSERT INTO dbo.PhieuChotCa
                    (MaChotCa, NgayChot, MaCa, MaNVGiao, TenNVNhan, TongDonNhan, TongDonGiao, TongDonHuy,
                     QuyDauCa, ThuTienMat, ChiTaiQuay, TienMatLyThuyet, TienMatThucTe, ChenhLech, GhiChuChenhLech)
                VALUES
                    (@Ma, GETDATE(), @MaCa, @NVGiao, @NVNhan, 0, 0, 0,
                     @Quy, @Thu, @Chi, @LyThuyet, @ThucTe, @Lech, @GhiChu);";

            using var conn = new SqlConnection(_connStr);
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@Ma", SqlDbType.VarChar, 20).Value = txtMaChot.Text.Trim();
            cmd.Parameters.Add("@MaCa", SqlDbType.VarChar, 20).Value = cboCaChot.SelectedValue?.ToString() ?? "CA01";
            cmd.Parameters.Add("@NVGiao", SqlDbType.VarChar, 20).Value = cboNVGiao.SelectedValue?.ToString() ?? "NV001";
            cmd.Parameters.Add("@NVNhan", SqlDbType.NVarChar, 100).Value = txtNVNhan.Text.Trim();
            cmd.Parameters.Add("@Quy", SqlDbType.Decimal).Value = numQuyDau.Value;
            cmd.Parameters.Add("@Thu", SqlDbType.Decimal).Value = numThuTM.Value;
            cmd.Parameters.Add("@Chi", SqlDbType.Decimal).Value = numChiQuay.Value;
            cmd.Parameters.Add("@LyThuyet", SqlDbType.Decimal).Value = lyThuyet;
            cmd.Parameters.Add("@ThucTe", SqlDbType.Decimal).Value = numThucTe.Value;
            cmd.Parameters.Add("@Lech", SqlDbType.Decimal).Value = lech;
            cmd.Parameters.Add("@GhiChu", SqlDbType.NVarChar, 255).Value = ghiChu;

            conn.Open();
            cmd.ExecuteNonQuery();
            txtMaChot.Text = $"CC{DateTime.Now:MMddHHmmss}";
            TaiPhieuChotCa();
            MessageBox.Show("Đã lưu phiếu chốt ca.", "Hoàn tất");
        }
    }
}