#nullable enable
using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using TH4_ERD_ModuleNhapLieu.Helpers;
using Color = System.Drawing.Color;
using Control = System.Windows.Forms.Control;
using Font = System.Drawing.Font;
using Padding = System.Windows.Forms.Padding;
using Point = System.Drawing.Point;
using Size = System.Drawing.Size;

namespace TH4_ERD_ModuleNhapLieu.Forms
{
    public sealed class FrmSanPhamDonHang : Form
    {
        private readonly string _connStr;

        private TabControl tabMain = null!;
        private DataGridView dgvSanPham = null!;
        private DataGridView dgvDonHang = null!;
        private DataGridView dgvChiTietDH = null!;

        private TextBox txtMaSP = null!;
        private TextBox txtTenSP = null!;
        private ComboBox cboDanhMuc = null!;
        private NumericUpDown numGiaNhap = null!;
        private NumericUpDown numGiaBan = null!;
        private NumericUpDown numTon = null!;

        private TextBox txtMaDH = null!;
        private ComboBox cboKH = null!;
        private ComboBox cboNV = null!;
        private ComboBox cboHinhThucTT = null!;
        private ComboBox cboTrangThaiDH = null!;
        private ComboBox cboSPDon = null!;
        private NumericUpDown numSLDon = null!;
        private Label lblTongDH = null!;

        private bool _isLoadingGrid;

        public FrmSanPhamDonHang(string connStr, int initialTab = 0)
        {
            _connStr = connStr;
            BuildUI();
            tabMain.SelectedIndex = Math.Clamp(initialTab, 0, 1);

            Load += (_, _) =>
            {
                TaiDanhMucSanPham();
                TaiDanhSachSanPham();
                TaiDanhMucDonHang();
                TaiDanhSachDonHang();
            };
        }

        private void BuildUI()
        {
            Text = "Sản phẩm & Đơn hàng - TikTok Shop";
            ClientSize = new Size(1280, 680);
            StartPosition = FormStartPosition.CenterScreen;

            tabMain = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.5f) };
            var tabSP = new TabPage("3. Sản phẩm & Tồn kho");
            var tabDH = new TabPage("4. Đơn hàng TikTok Shop");

            BuildTabSanPham(tabSP);
            BuildTabDonHang(tabDH);

            tabMain.TabPages.AddRange(new[] { tabSP, tabDH });
            Controls.Add(tabMain);
        }

        private void BuildTabSanPham(TabPage page)
        {
            var tlp = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 320F));
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            var pnlLeft = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(12) };
            int y = 10;
            void AddCtrl(string label, Control c)
            {
                pnlLeft.Controls.Add(new Label { Text = label, Location = new Point(10, y), Size = new Size(290, 20) });
                c.Location = new Point(10, y + 22);
                c.Size = new Size(290, 28);
                pnlLeft.Controls.Add(c);
                y += 56;
            }

            txtMaSP = new TextBox();
            txtTenSP = new TextBox();
            cboDanhMuc = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            numGiaNhap = new NumericUpDown { Maximum = 1000000000, Increment = 10000 };
            numGiaBan = new NumericUpDown { Maximum = 1000000000, Increment = 10000 };
            numTon = new NumericUpDown { Maximum = 1000000, Value = 10 };

            AddCtrl("Mã SP (MaSP)", txtMaSP);
            AddCtrl("Tên sản phẩm", txtTenSP);
            AddCtrl("Danh mục", cboDanhMuc);
            AddCtrl("Giá nhập", numGiaNhap);
            AddCtrl("Giá bán", numGiaBan);
            AddCtrl("Số lượng tồn", numTon);

            var btnLuuSP = new Button
            {
                Text = "Lưu / Cập nhật SP",
                Location = new Point(10, y + 8),
                Size = new Size(290, 38),
                BackColor = Color.FromArgb(15, 118, 110),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnLuuSP.Click += (_, _) => LuuSanPham();
            pnlLeft.Controls.Add(btnLuuSP);

            var rightWrap = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
            rightWrap.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            rightWrap.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var bar = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(8, 8, 8, 4),
                BackColor = Color.FromArgb(241, 245, 249)
            };
            var btnNapExcel = new Button { Text = "Nạp Excel", Size = new Size(105, 30) };
            var btnThemVao = new Button { Text = "Thêm vào", Size = new Size(105, 30) };
            var btnXuatExcel = new Button { Text = "Xuất Excel", Size = new Size(105, 30) };
            var btnTaiLai = new Button { Text = "Tải lại", Size = new Size(90, 30) };

            btnNapExcel.Click += (_, _) => NapExcelSanPham();
            btnThemVao.Click += (_, _) => ThemSanPhamTuGridVaoDb();
            btnXuatExcel.Click += (_, _) => XuatExcelSanPham();
            btnTaiLai.Click += (_, _) => TaiDanhSachSanPham();

            bar.Controls.AddRange(new Control[] { btnNapExcel, btnThemVao, btnXuatExcel, btnTaiLai });

            dgvSanPham = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvSanPham.SelectionChanged += (_, _) => ChonSanPham();
            dgvSanPham.DataBindingComplete += (_, _) => HighlightLowStock();

            rightWrap.Controls.Add(bar, 0, 0);
            rightWrap.Controls.Add(dgvSanPham, 0, 1);

            tlp.Controls.Add(pnlLeft, 0, 0);
            tlp.Controls.Add(rightWrap, 1, 0);
            page.Controls.Add(tlp);
        }

        private void BuildTabDonHang(TabPage page)
        {
            var tlp = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 340F));
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            var pnlLeft = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(12) };
            int y = 10;
            void AddCtrl(string label, Control c)
            {
                pnlLeft.Controls.Add(new Label { Text = label, Location = new Point(10, y), Size = new Size(310, 20) });
                c.Location = new Point(10, y + 22);
                c.Size = new Size(310, 28);
                pnlLeft.Controls.Add(c);
                y += 54;
            }

            txtMaDH = new TextBox { Text = $"DH{DateTime.Now:MMddHHmm}" };
            cboKH = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            cboNV = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            cboHinhThucTT = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            cboHinhThucTT.Items.AddRange(new object[] { "COD", "Online" });
            cboHinhThucTT.SelectedIndex = 0;

            cboTrangThaiDH = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            cboTrangThaiDH.Items.AddRange(new object[] { "Chờ xác nhận", "Đang giao", "Hoàn thành", "Đã hủy", "Hoàn hàng" });
            cboTrangThaiDH.SelectedIndex = 0;

            cboSPDon = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            numSLDon = new NumericUpDown { Minimum = 1, Maximum = 10000, Value = 1 };

            AddCtrl("Mã đơn (MaDH)", txtMaDH);
            AddCtrl("Khách hàng", cboKH);
            AddCtrl("Nhân viên xử lý", cboNV);
            AddCtrl("Hình thức TT", cboHinhThucTT);
            AddCtrl("Trạng thái", cboTrangThaiDH);
            AddCtrl("Sản phẩm thêm vào đơn", cboSPDon);
            AddCtrl("Số lượng", numSLDon);

            var btnTaoDon = new Button
            {
                Text = "Tạo đơn & Trừ tồn kho",
                Location = new Point(10, y + 6),
                Size = new Size(310, 38),
                BackColor = Color.FromArgb(30, 64, 175),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnTaoDon.Click += (_, _) => TaoDonHangTransaction();
            pnlLeft.Controls.Add(btnTaoDon);

            var rightGrid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4 };
            rightGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            rightGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            rightGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            rightGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            var bar = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(8, 8, 8, 4),
                BackColor = Color.FromArgb(241, 245, 249)
            };
            var btnXuatDH = new Button { Text = "Xuất Excel đơn", Size = new Size(125, 30) };
            btnXuatDH.Click += (_, _) =>
            {
                if (dgvDonHang.DataSource is DataTable dt)
                    ExcelHelper.XuatDataTableRaExcel(dt, "DonHang", $"DonHang_{DateTime.Now:yyyyMMdd}.xlsx");
            };
            bar.Controls.Add(btnXuatDH);

            dgvDonHang = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvDonHang.SelectionChanged += (_, _) => TaiChiTietDonHang();

            lblTongDH = new Label
            {
                Dock = DockStyle.Fill,
                Text = "Chi tiết đơn hàng (chọn 1 đơn ở trên)",
                BackColor = Color.FromArgb(241, 245, 249),
                Padding = new Padding(8, 6, 8, 4),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };

            dgvChiTietDH = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            rightGrid.Controls.Add(bar, 0, 0);
            rightGrid.Controls.Add(dgvDonHang, 0, 1);
            rightGrid.Controls.Add(lblTongDH, 0, 2);
            rightGrid.Controls.Add(dgvChiTietDH, 0, 3);

            tlp.Controls.Add(pnlLeft, 0, 0);
            tlp.Controls.Add(rightGrid, 1, 0);
            page.Controls.Add(tlp);
        }

        private void TaiDanhMucSanPham()
        {
            using var conn = new SqlConnection(_connStr);
            using var da = new SqlDataAdapter("SELECT MaDM, MaDM + ' - ' + TenDM AS DisplayText FROM dbo.DanhMuc ORDER BY MaDM", conn);
            var dt = new DataTable();
            da.Fill(dt);
            cboDanhMuc.DataSource = dt;
            cboDanhMuc.DisplayMember = "DisplayText";
            cboDanhMuc.ValueMember = "MaDM";
        }

        private void TaiDanhSachSanPham()
        {
            _isLoadingGrid = true;
            try
            {
                using var conn = new SqlConnection(_connStr);
                const string sql = @"
                    SELECT sp.MaSP, sp.TenSP, dm.TenDM, sp.DonViTinh, sp.GiaNhap, sp.GiaBan,
                           sp.SoLuongTon, sp.DinhMucToiThieu, sp.MaDM
                    FROM dbo.SanPham sp
                    INNER JOIN dbo.DanhMuc dm ON sp.MaDM = dm.MaDM
                    ORDER BY sp.MaSP;";
                using var da = new SqlDataAdapter(sql, conn);
                var dt = new DataTable();
                da.Fill(dt);
                dgvSanPham.DataSource = dt;
            }
            finally
            {
                _isLoadingGrid = false;
            }
            ChonSanPham();
        }

        private void ChonSanPham()
        {
            if (_isLoadingGrid) return;
            if (dgvSanPham.CurrentRow?.DataBoundItem is not DataRowView drv) return;
            var cols = drv.Row.Table.Columns;
            if (!cols.Contains("MaSP")) return;

            txtMaSP.Text = drv["MaSP"]?.ToString() ?? "";
            if (cols.Contains("TenSP")) txtTenSP.Text = drv["TenSP"]?.ToString() ?? "";
            if (cols.Contains("MaDM")) cboDanhMuc.SelectedValue = drv["MaDM"]?.ToString() ?? "";
            if (cols.Contains("GiaNhap")) numGiaNhap.Value = Math.Clamp(ParseDecimal(drv["GiaNhap"]), numGiaNhap.Minimum, numGiaNhap.Maximum);
            if (cols.Contains("GiaBan")) numGiaBan.Value = Math.Clamp(ParseDecimal(drv["GiaBan"]), numGiaBan.Minimum, numGiaBan.Maximum);
            if (cols.Contains("SoLuongTon")) numTon.Value = Math.Clamp(ParseInt(drv["SoLuongTon"]), numTon.Minimum, numTon.Maximum);
        }

        private void HighlightLowStock()
        {
            if (!dgvSanPham.Columns.Contains("SoLuongTon") || !dgvSanPham.Columns.Contains("DinhMucToiThieu")) return;
            foreach (DataGridViewRow r in dgvSanPham.Rows)
            {
                if (r.DataBoundItem is not DataRowView drv) continue;
                int ton = ParseInt(drv["SoLuongTon"]);
                int min = ParseInt(drv["DinhMucToiThieu"]);
                r.DefaultCellStyle.BackColor = ton <= min ? Color.MistyRose : Color.White;
            }
        }

        private void NapExcelSanPham()
        {
            var dt = ExcelHelper.ChonVaDocExcel("Chọn file Excel Sản phẩm (.xlsx)");
            if (dt == null || dt.Rows.Count == 0) return;

            _isLoadingGrid = true;
            try
            {
                dgvSanPham.DataSource = dt;
            }
            finally
            {
                _isLoadingGrid = false;
            }
            MessageBox.Show($"Đã nạp {dt.Rows.Count} dòng từ Excel. Bấm 'Thêm vào' để lưu vào SQL Server.", "Nạp Excel");
        }

        private void ThemSanPhamTuGridVaoDb()
        {
            if (dgvSanPham.DataSource is not DataTable dt || dt.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có dữ liệu để thêm.", "Thông báo");
                return;
            }
            if (!dt.Columns.Contains("MaSP"))
            {
                MessageBox.Show("File Excel thiếu cột MaSP.", "Lỗi định dạng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            const string sql = @"
                MERGE dbo.SanPham AS t
                USING (SELECT @MaSP AS MaSP) AS s ON t.MaSP = s.MaSP
                WHEN MATCHED THEN
                    UPDATE SET TenSP = @TenSP, MaDM = @MaDM, DonViTinh = @DVT,
                               GiaNhap = @GiaNhap, GiaBan = @GiaBan, SoLuongTon = @Ton, DinhMucToiThieu = @MinTon
                WHEN NOT MATCHED THEN
                    INSERT (MaSP, MaVach, TenSP, MaDM, DonViTinh, GiaNhap, GiaBan, SoLuongTon, DinhMucToiThieu, TrangThai)
                    VALUES (@MaSP, @MaSP, @TenSP, @MaDM, @DVT, @GiaNhap, @GiaBan, @Ton, @MinTon, 1);";

            using var conn = new SqlConnection(_connStr);
            conn.Open();
            using var tx = conn.BeginTransaction();
            try
            {
                int count = 0;
                foreach (DataRow r in dt.Rows)
                {
                    string maSP = r["MaSP"]?.ToString()?.Trim() ?? "";
                    if (string.IsNullOrEmpty(maSP)) continue;

                    string tenSP = dt.Columns.Contains("TenSP") && !string.IsNullOrWhiteSpace(r["TenSP"]?.ToString())
                        ? r["TenSP"].ToString()!.Trim() : maSP;
                    string maDM = dt.Columns.Contains("MaDM") && !string.IsNullOrWhiteSpace(r["MaDM"]?.ToString())
                        ? r["MaDM"].ToString()!.Trim() : "DM001";
                    string dvt = dt.Columns.Contains("DonViTinh") && !string.IsNullOrWhiteSpace(r["DonViTinh"]?.ToString())
                        ? r["DonViTinh"].ToString()!.Trim() : "Cái";
                    decimal giaNhap = dt.Columns.Contains("GiaNhap") ? ParseDecimal(r["GiaNhap"]) : 0m;
                    decimal giaBan = dt.Columns.Contains("GiaBan") ? ParseDecimal(r["GiaBan"]) : 0m;
                    int ton = dt.Columns.Contains("SoLuongTon") ? ParseInt(r["SoLuongTon"]) : 0;
                    int minTon = dt.Columns.Contains("DinhMucToiThieu") ? ParseInt(r["DinhMucToiThieu"]) : 10;
                    if (minTon <= 0) minTon = 10;

                    using var cmd = new SqlCommand(sql, conn, tx);
                    cmd.Parameters.Add("@MaSP", SqlDbType.VarChar, 20).Value = maSP;
                    cmd.Parameters.Add("@TenSP", SqlDbType.NVarChar, 150).Value = tenSP;
                    cmd.Parameters.Add("@MaDM", SqlDbType.VarChar, 15).Value = maDM;
                    cmd.Parameters.Add("@DVT", SqlDbType.NVarChar, 20).Value = dvt;
                    cmd.Parameters.Add("@GiaNhap", SqlDbType.Decimal).Value = giaNhap;
                    cmd.Parameters.Add("@GiaBan", SqlDbType.Decimal).Value = giaBan;
                    cmd.Parameters.Add("@Ton", SqlDbType.Int).Value = ton;
                    cmd.Parameters.Add("@MinTon", SqlDbType.Int).Value = minTon;
                    cmd.ExecuteNonQuery();
                    count++;
                }

                tx.Commit();
                TaiDanhSachSanPham();
                TaiDanhMucDonHang();
                MessageBox.Show($"Đã đồng bộ {count} sản phẩm vào SQL Server.", "Hoàn tất");
            }
            catch (Exception ex)
            {
                tx.Rollback();
                MessageBox.Show($"Lỗi thêm Excel sản phẩm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void XuatExcelSanPham()
        {
            if (dgvSanPham.DataSource is not DataTable dt) return;
            ExcelHelper.XuatDataTableRaExcel(dt, "SanPham", $"SanPham_{DateTime.Now:yyyyMMdd}.xlsx");
        }

        private void LuuSanPham()
        {
            if (string.IsNullOrWhiteSpace(txtMaSP.Text) || string.IsNullOrWhiteSpace(txtTenSP.Text)) return;
            const string sql = @"
                MERGE dbo.SanPham AS t
                USING (SELECT @MaSP AS MaSP) AS s ON t.MaSP = s.MaSP
                WHEN MATCHED THEN
                    UPDATE SET TenSP = @TenSP, MaDM = @MaDM, GiaNhap = @GiaNhap, GiaBan = @GiaBan, SoLuongTon = @Ton
                WHEN NOT MATCHED THEN
                    INSERT (MaSP, MaVach, TenSP, MaDM, DonViTinh, GiaNhap, GiaBan, SoLuongTon, DinhMucToiThieu, TrangThai)
                    VALUES (@MaSP, @MaSP, @TenSP, @MaDM, 'Cái', @GiaNhap, @GiaBan, @Ton, 10, 1);";

            using var conn = new SqlConnection(_connStr);
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@MaSP", SqlDbType.VarChar, 20).Value = txtMaSP.Text.Trim();
            cmd.Parameters.Add("@TenSP", SqlDbType.NVarChar, 150).Value = txtTenSP.Text.Trim();
            cmd.Parameters.Add("@MaDM", SqlDbType.VarChar, 15).Value = cboDanhMuc.SelectedValue?.ToString() ?? "DM001";
            cmd.Parameters.Add("@GiaNhap", SqlDbType.Decimal).Value = numGiaNhap.Value;
            cmd.Parameters.Add("@GiaBan", SqlDbType.Decimal).Value = numGiaBan.Value;
            cmd.Parameters.Add("@Ton", SqlDbType.Int).Value = (int)numTon.Value;

            conn.Open();
            cmd.ExecuteNonQuery();
            TaiDanhSachSanPham();
            TaiDanhMucDonHang();
            MessageBox.Show("Đã lưu sản phẩm.", "Hoàn tất");
        }

        private void TaiDanhMucDonHang()
        {
            using var conn = new SqlConnection(_connStr);

            var dtKH = new DataTable();
            new SqlDataAdapter("SELECT MaKH, MaKH + ' - ' + TenKH AS DisplayText FROM dbo.KhachHang ORDER BY MaKH", conn).Fill(dtKH);
            cboKH.DataSource = dtKH; cboKH.DisplayMember = "DisplayText"; cboKH.ValueMember = "MaKH";

            var dtNV = new DataTable();
            new SqlDataAdapter("SELECT MaNV, MaNV + ' - ' + HoTen AS DisplayText FROM dbo.NhanVien ORDER BY MaNV", conn).Fill(dtNV);
            cboNV.DataSource = dtNV; cboNV.DisplayMember = "DisplayText"; cboNV.ValueMember = "MaNV";

            var dtSP = new DataTable();
            new SqlDataAdapter("SELECT MaSP, MaSP + ' - ' + TenSP + ' (' + CAST(GiaBan AS VARCHAR(20)) + ')' AS DisplayText FROM dbo.SanPham ORDER BY MaSP", conn).Fill(dtSP);
            cboSPDon.DataSource = dtSP; cboSPDon.DisplayMember = "DisplayText"; cboSPDon.ValueMember = "MaSP";
        }

        private void TaiDanhSachDonHang()
        {
            using var conn = new SqlConnection(_connStr);
            const string sql = @"
                SELECT dh.MaDH, dh.NgayLap, dh.KenhBan, dh.MaNV, dh.MaKH, kh.TenKH,
                       dh.TongTienHang, dh.TongThanhToan, dh.HinhThucTT, dh.TrangThai
                FROM dbo.DonHang dh
                INNER JOIN dbo.KhachHang kh ON dh.MaKH = kh.MaKH
                ORDER BY dh.NgayLap DESC, dh.MaDH DESC;";
            var dt = new DataTable();
            new SqlDataAdapter(sql, conn).Fill(dt);
            dgvDonHang.DataSource = dt;
            TaiChiTietDonHang();
        }

        private void TaiChiTietDonHang()
        {
            if (dgvDonHang.CurrentRow?.DataBoundItem is not DataRowView drv) return;
            string maDH = drv["MaDH"]?.ToString() ?? "";
            using var conn = new SqlConnection(_connStr);
            const string sql = @"
                SELECT ct.MaDH, ct.MaSP, sp.TenSP, ct.SoLuong, ct.DonGiaBan, ct.ThanhTien
                FROM dbo.ChiTietDonHang ct
                INNER JOIN dbo.SanPham sp ON ct.MaSP = sp.MaSP
                WHERE ct.MaDH = @MaDH;";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@MaDH", SqlDbType.VarChar, 20).Value = maDH;
            var dt = new DataTable();
            new SqlDataAdapter(cmd).Fill(dt);
            dgvChiTietDH.DataSource = dt;
            lblTongDH.Text = $"Chi tiết đơn {maDH} | Tổng thanh toán: {ParseDecimal(drv["TongThanhToan"]):N0}đ";
        }

        private void TaoDonHangTransaction()
        {
            string maDH = txtMaDH.Text.Trim();
            string maSP = cboSPDon.SelectedValue?.ToString() ?? "";
            int sl = (int)numSLDon.Value;
            if (string.IsNullOrWhiteSpace(maDH) || string.IsNullOrWhiteSpace(maSP)) return;

            using var conn = new SqlConnection(_connStr);
            conn.Open();
            using var tx = conn.BeginTransaction();
            try
            {
                decimal giaBan, thanhTien;
                using (var cmdPrice = new SqlCommand("SELECT GiaBan, SoLuongTon FROM dbo.SanPham WHERE MaSP = @MaSP", conn, tx))
                {
                    cmdPrice.Parameters.Add("@MaSP", SqlDbType.VarChar, 20).Value = maSP;
                    using var rd = cmdPrice.ExecuteReader();
                    if (!rd.Read()) throw new InvalidOperationException("Không tìm thấy sản phẩm.");
                    giaBan = rd.GetDecimal(0);
                    int ton = rd.GetInt32(1);
                    if (ton < sl) throw new InvalidOperationException($"Không đủ tồn kho (còn {ton}).");
                }
                thanhTien = giaBan * sl;

                using (var cmdDH = new SqlCommand(@"
                    INSERT INTO dbo.DonHang (MaDH, MaVanDon, NgayLap, KenhBan, MaNV, MaKH, TongTienHang, GiamGia, PhiSan, TongThanhToan, HinhThucTT, TrangThai)
                    VALUES (@MaDH, @VD, GETDATE(), 'TikTok Shop', @MaNV, @MaKH, @Tong, 0, 0, @Tong, @TT, @TrangThai);", conn, tx))
                {
                    cmdDH.Parameters.Add("@MaDH", SqlDbType.VarChar, 20).Value = maDH;
                    cmdDH.Parameters.Add("@VD", SqlDbType.VarChar, 50).Value = "VD_" + maDH;
                    cmdDH.Parameters.Add("@MaNV", SqlDbType.VarChar, 20).Value = cboNV.SelectedValue?.ToString() ?? "NV001";
                    cmdDH.Parameters.Add("@MaKH", SqlDbType.VarChar, 20).Value = cboKH.SelectedValue?.ToString() ?? "KH001";
                    cmdDH.Parameters.Add("@Tong", SqlDbType.Decimal).Value = thanhTien;
                    cmdDH.Parameters.Add("@TT", SqlDbType.NVarChar, 30).Value = cboHinhThucTT.Text;
                    cmdDH.Parameters.Add("@TrangThai", SqlDbType.NVarChar, 30).Value = cboTrangThaiDH.Text;
                    cmdDH.ExecuteNonQuery();
                }

                using (var cmdCT = new SqlCommand(@"
                    INSERT INTO dbo.ChiTietDonHang (MaDH, MaSP, SoLuong, DonGiaBan, ThanhTien)
                    VALUES (@MaDH, @MaSP, @SL, @Gia, @ThanhTien);", conn, tx))
                {
                    cmdCT.Parameters.Add("@MaDH", SqlDbType.VarChar, 20).Value = maDH;
                    cmdCT.Parameters.Add("@MaSP", SqlDbType.VarChar, 20).Value = maSP;
                    cmdCT.Parameters.Add("@SL", SqlDbType.Int).Value = sl;
                    cmdCT.Parameters.Add("@Gia", SqlDbType.Decimal).Value = giaBan;
                    cmdCT.Parameters.Add("@ThanhTien", SqlDbType.Decimal).Value = thanhTien;
                    cmdCT.ExecuteNonQuery();
                }

                using (var cmdKho = new SqlCommand(
                    "UPDATE dbo.SanPham SET SoLuongTon = SoLuongTon - @SL WHERE MaSP = @MaSP;", conn, tx))
                {
                    cmdKho.Parameters.Add("@SL", SqlDbType.Int).Value = sl;
                    cmdKho.Parameters.Add("@MaSP", SqlDbType.VarChar, 20).Value = maSP;
                    cmdKho.ExecuteNonQuery();
                }

                tx.Commit();
                txtMaDH.Text = $"DH{DateTime.Now:MMddHHmmss}";
                TaiDanhSachDonHang();
                TaiDanhSachSanPham();
                MessageBox.Show("Đã tạo đơn hàng và trừ tồn kho.", "Hoàn tất");
            }
            catch (Exception ex)
            {
                tx.Rollback();
                MessageBox.Show($"Lỗi tạo đơn: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static decimal ParseDecimal(object? raw)
        {
            string s = (raw?.ToString() ?? "").Trim();
            if (decimal.TryParse(s, NumberStyles.Any, CultureInfo.CurrentCulture, out var v)) return v;
            if (decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out v)) return v;
            return 0m;
        }

        private static int ParseInt(object? raw)
        {
            string s = (raw?.ToString() ?? "").Trim();
            if (int.TryParse(s, NumberStyles.Any, CultureInfo.CurrentCulture, out var v)) return v;
            if (decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var d)) return (int)d;
            return 0;
        }
    }
}