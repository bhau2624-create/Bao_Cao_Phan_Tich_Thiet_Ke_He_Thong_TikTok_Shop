#nullable enable
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using ClosedXML.Excel;
using Microsoft.Data.SqlClient;
using Color = System.Drawing.Color;
using Control = System.Windows.Forms.Control;
using Font = System.Drawing.Font;
using Padding = System.Windows.Forms.Padding;
using Point = System.Drawing.Point;
using Size = System.Drawing.Size;

namespace TH4_ERD_ModuleNhapLieu.Forms
{
    public partial class FrmPhanCaChamCong : Form
    {
        private System.ComponentModel.IContainer? components = null;

        private TableLayoutPanel tlpMain = null!;
        private Panel pnlLeft = null!;
        private Panel pnlRight = null!;
        private Panel pnlRightTop = null!;
        private Panel pnlStatus = null!;

        private Label lblNV = null!;
        private ComboBox cboNhanVien = null!;
        private Label lblNgay = null!;
        private DateTimePicker dtpNgayLamViec = null!;
        private Label lblCa = null!;
        private ComboBox cboCaLamViec = null!;
        private Label lblGioVao = null!;
        private DateTimePicker dtpGioVao = null!;
        private Label lblGioRa = null!;
        private DateTimePicker dtpGioRa = null!;
        private Label lblNguon = null!;
        private TextBox txtNguonNhap = null!;
        private Label lblTrangThai = null!;
        private ComboBox cboTrangThai = null!;
        private Button btnLuuDB = null!;

        private Label lblTu = null!;
        private DateTimePicker dtpTuNgay = null!;
        private Label lblDen = null!;
        private DateTimePicker dtpDenNgay = null!;
        private Button btnLoc = null!;
        private Button btnThemDong = null!;
        private Button btnNapExcel = null!;
        private Button btnThemExcel = null!;
        private Button btnXuatExcel = null!;
        private Button btnMoChotCa = null!;

        private DataGridView dgvPhanCa = null!;
        private Label lblStatus = null!;

        private readonly string _connStr;
        private DataTable _dtGrid = new();

        public FrmPhanCaChamCong(string connStr, DateTime? ngayMacDinh = null)
        {
            _connStr = connStr;
            InitializeComponent();

            var baseDate = (ngayMacDinh ?? DateTime.Today).Date;
            dtpNgayLamViec.Value = baseDate;
            dtpTuNgay.Value = baseDate.AddDays(-7);
            dtpDenNgay.Value = baseDate.AddDays(7);
            dtpGioVao.Value = DateTime.Today.AddHours(7).AddMinutes(30);
            dtpGioRa.Value = DateTime.Today.AddHours(17).AddMinutes(0);

            dgvPhanCa.SelectionChanged += (_, _) => DongBoFormTuDongChon();
            dgvPhanCa.DataBindingComplete += (_, _) => HighlightRows();
            Load += FrmPhanCaChamCong_Load;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            tlpMain = new TableLayoutPanel();
            pnlLeft = new Panel();
            pnlRight = new Panel();
            pnlRightTop = new Panel();
            pnlStatus = new Panel();

            lblNV = new Label();
            cboNhanVien = new ComboBox();
            lblNgay = new Label();
            dtpNgayLamViec = new DateTimePicker();
            lblCa = new Label();
            cboCaLamViec = new ComboBox();
            lblGioVao = new Label();
            dtpGioVao = new DateTimePicker();
            lblGioRa = new Label();
            dtpGioRa = new DateTimePicker();
            lblNguon = new Label();
            txtNguonNhap = new TextBox();
            lblTrangThai = new Label();
            cboTrangThai = new ComboBox();
            btnLuuDB = new Button();

            lblTu = new Label();
            dtpTuNgay = new DateTimePicker();
            lblDen = new Label();
            dtpDenNgay = new DateTimePicker();
            btnLoc = new Button();
            btnThemDong = new Button();
            btnNapExcel = new Button();
            btnThemExcel = new Button();
            btnXuatExcel = new Button();
            btnMoChotCa = new Button();

            dgvPhanCa = new DataGridView();
            lblStatus = new Label();

            ((System.ComponentModel.ISupportInitialize)dgvPhanCa).BeginInit();
            tlpMain.SuspendLayout();
            pnlRight.SuspendLayout();
            SuspendLayout();

            Text = "Phân ca & Chấm công (PhanCa_ChamCong)";
            ClientSize = new Size(1260, 620);
            MinimumSize = new Size(800, 500);
            StartPosition = FormStartPosition.CenterScreen;

            tlpMain.Dock = DockStyle.Fill;
            tlpMain.ColumnCount = 2;
            tlpMain.RowCount = 1;
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 325F));
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            pnlLeft.Dock = DockStyle.Fill;
            pnlLeft.BackColor = Color.White;
            pnlLeft.Padding = new Padding(12);

            int y = 12;
            void AddField(Label lbl, string text, Control ctrl)
            {
                lbl.Text = text;
                lbl.Location = new Point(12, y);
                lbl.Size = new Size(295, 20);
                lbl.Font = new Font("Segoe UI", 9.5f);

                ctrl.Location = new Point(12, y + 22);
                ctrl.Size = new Size(295, 28);
                ctrl.Font = new Font("Segoe UI", 9.5f);

                pnlLeft.Controls.Add(lbl);
                pnlLeft.Controls.Add(ctrl);
                y += 58;
            }

            cboNhanVien.DropDownStyle = ComboBoxStyle.DropDownList;
            dtpNgayLamViec.Format = DateTimePickerFormat.Short;
            cboCaLamViec.DropDownStyle = ComboBoxStyle.DropDownList;
            dtpGioVao.Format = DateTimePickerFormat.Time;
            dtpGioVao.ShowUpDown = true;
            dtpGioRa.Format = DateTimePickerFormat.Time;
            dtpGioRa.ShowUpDown = true;
            txtNguonNhap.Text = "Form/Excel";
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.Items.AddRange(new object[] { "Chờ đối soát", "Đã đối soát", "Nghỉ phép", "Vắng mặt" });
            cboTrangThai.SelectedIndex = 0;

            AddField(lblNV, "Nhân viên (MaNV)", cboNhanVien);
            AddField(lblNgay, "Ngày làm việc", dtpNgayLamViec);
            AddField(lblCa, "Ca làm việc (MaCa)", cboCaLamViec);
            AddField(lblGioVao, "Giờ vào", dtpGioVao);
            AddField(lblGioRa, "Giờ ra", dtpGioRa);
            AddField(lblNguon, "Nguồn nhập", txtNguonNhap);
            AddField(lblTrangThai, "Trạng thái", cboTrangThai);

            btnLuuDB.Text = "Lưu phân ca / chấm công";
            btnLuuDB.Location = new Point(12, y + 8);
            btnLuuDB.Size = new Size(295, 38);
            btnLuuDB.BackColor = Color.FromArgb(30, 64, 175);
            btnLuuDB.ForeColor = Color.White;
            btnLuuDB.FlatStyle = FlatStyle.Flat;
            btnLuuDB.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btnLuuDB.Click += BtnLuuDB_Click;
            pnlLeft.Controls.Add(btnLuuDB);

            pnlRight.Dock = DockStyle.Fill;

            pnlRightTop.Dock = DockStyle.Top;
            pnlRightTop.Height = 48;
            pnlRightTop.BackColor = Color.White;
            pnlRightTop.Padding = new Padding(8);

            lblTu.Text = "Từ";
            lblTu.Location = new Point(8, 15);
            lblTu.Size = new Size(26, 20);
            dtpTuNgay.Format = DateTimePickerFormat.Short;
            dtpTuNgay.Location = new Point(36, 11);
            dtpTuNgay.Size = new Size(106, 26);

            lblDen.Text = "Đến";
            lblDen.Location = new Point(150, 15);
            lblDen.Size = new Size(34, 20);
            dtpDenNgay.Format = DateTimePickerFormat.Short;
            dtpDenNgay.Location = new Point(186, 11);
            dtpDenNgay.Size = new Size(106, 26);

            btnLoc.Text = "Lọc";
            btnLoc.Location = new Point(302, 10);
            btnLoc.Size = new Size(62, 28);
            btnLoc.Click += BtnLoc_Click;

            btnThemDong.Text = "+ Thêm dòng";
            btnThemDong.Location = new Point(372, 10);
            btnThemDong.Size = new Size(96, 28);
            btnThemDong.Click += BtnThemDong_Click;

            btnNapExcel.Text = "Nạp Excel";
            btnNapExcel.Location = new Point(476, 10);
            btnNapExcel.Size = new Size(92, 28);
            btnNapExcel.Click += BtnNapExcel_Click;

            btnThemExcel.Text = "Thêm vào Excel";
            btnThemExcel.Location = new Point(576, 10);
            btnThemExcel.Size = new Size(118, 28);
            btnThemExcel.Click += BtnThemExcel_Click;

            btnXuatExcel.Text = "Xuất Excel";
            btnXuatExcel.Location = new Point(702, 10);
            btnXuatExcel.Size = new Size(98, 28);
            btnXuatExcel.Click += BtnXuatExcel_Click;

            btnMoChotCa.Text = "Chốt ca";
            btnMoChotCa.Location = new Point(808, 10);
            btnMoChotCa.Size = new Size(84, 28);
            btnMoChotCa.Click += BtnMoChotCa_Click;

            pnlRightTop.Controls.AddRange(new Control[]
            {
                lblTu, dtpTuNgay, lblDen, dtpDenNgay,
                btnLoc, btnThemDong, btnNapExcel, btnThemExcel, btnXuatExcel, btnMoChotCa
            });

            pnlStatus.Dock = DockStyle.Bottom;
            pnlStatus.Height = 28;
            pnlStatus.BackColor = Color.FromArgb(241, 245, 249);
            pnlStatus.Padding = new Padding(8, 5, 8, 5);

            lblStatus.Dock = DockStyle.Fill;
            lblStatus.Text = "Sẵn sàng.";
            pnlStatus.Controls.Add(lblStatus);

            dgvPhanCa.Dock = DockStyle.Fill;
            dgvPhanCa.ReadOnly = true;
            dgvPhanCa.AllowUserToAddRows = false;
            dgvPhanCa.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPhanCa.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPhanCa.BackgroundColor = Color.FromArgb(150, 150, 150);

            pnlRight.Controls.Add(dgvPhanCa);
            pnlRight.Controls.Add(pnlStatus);
            pnlRight.Controls.Add(pnlRightTop);

            tlpMain.Controls.Add(pnlLeft, 0, 0);
            tlpMain.Controls.Add(pnlRight, 1, 0);
            Controls.Add(tlpMain);

            ((System.ComponentModel.ISupportInitialize)dgvPhanCa).EndInit();
            pnlRight.ResumeLayout(false);
            tlpMain.ResumeLayout(false);
            ResumeLayout(false);
        }

        private void FrmPhanCaChamCong_Load(object? sender, EventArgs e)
        {
            TaiDanhMuc();
            TaiDanhSach();
        }

        private void BtnLoc_Click(object? sender, EventArgs e) => TaiDanhSach();

        private void TaiDanhMuc()
        {
            try
            {
                using var conn = new SqlConnection(_connStr);

                using (var daNV = new SqlDataAdapter(
                    "SELECT MaNV, MaNV + ' - ' + HoTen AS DisplayText FROM dbo.NhanVien ORDER BY MaNV", conn))
                {
                    var dt = new DataTable();
                    daNV.Fill(dt);
                    cboNhanVien.DataSource = dt;
                    cboNhanVien.DisplayMember = "DisplayText";
                    cboNhanVien.ValueMember = "MaNV";
                }

                using (var daCa = new SqlDataAdapter(
                    "SELECT MaCa, MaCa + ' - ' + TenCa AS DisplayText FROM dbo.CaLamViec ORDER BY MaCa", conn))
                {
                    var dt = new DataTable();
                    daCa.Fill(dt);
                    cboCaLamViec.DataSource = dt;
                    cboCaLamViec.DisplayMember = "DisplayText";
                    cboCaLamViec.ValueMember = "MaCa";
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"Lỗi tải danh mục: {ex.Message}";
            }
        }

        private void TaiDanhSach()
        {
            try
            {
                using var conn = new SqlConnection(_connStr);
                const string sql = @"
                    SELECT pc.NgayLamViec, pc.MaCa, pc.MaNV, nv.HoTen,
                           pc.GioVao, pc.GioRa, pc.NguonNhap, pc.TrangThai,
                           CAST(N'' AS NVARCHAR(255)) AS Loi
                    FROM dbo.PhanCa_ChamCong pc
                    INNER JOIN dbo.NhanVien nv ON pc.MaNV = nv.MaNV
                    WHERE pc.NgayLamViec BETWEEN @TuNgay AND @DenNgay
                    ORDER BY pc.NgayLamViec DESC, pc.MaCa, pc.MaNV;";

                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.Add("@TuNgay", SqlDbType.Date).Value = dtpTuNgay.Value.Date;
                cmd.Parameters.Add("@DenNgay", SqlDbType.Date).Value = dtpDenNgay.Value.Date;

                using var da = new SqlDataAdapter(cmd);
                _dtGrid = new DataTable();
                da.Fill(_dtGrid);
                dgvPhanCa.DataSource = _dtGrid;

                FormatGrid();
                HighlightRows();
                CapNhatStatus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải danh sách phân ca: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EnsureGridSchema()
        {
            if (_dtGrid.Columns.Count > 0) return;
            _dtGrid.Columns.Add("NgayLamViec", typeof(DateTime));
            _dtGrid.Columns.Add("MaCa", typeof(string));
            _dtGrid.Columns.Add("MaNV", typeof(string));
            _dtGrid.Columns.Add("HoTen", typeof(string));
            _dtGrid.Columns.Add("GioVao", typeof(DateTime));
            _dtGrid.Columns.Add("GioRa", typeof(DateTime));
            _dtGrid.Columns.Add("NguonNhap", typeof(string));
            _dtGrid.Columns.Add("TrangThai", typeof(string));
            _dtGrid.Columns.Add("Loi", typeof(string));
            dgvPhanCa.DataSource = _dtGrid;
        }

        private void FormatGrid()
        {
            if (dgvPhanCa.Columns["NgayLamViec"] is { } cNgay)
                cNgay.DefaultCellStyle.Format = "dd/MM/yyyy";
            if (dgvPhanCa.Columns["GioVao"] is { } cVao)
                cVao.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            if (dgvPhanCa.Columns["GioRa"] is { } cRa)
                cRa.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
        }

        private void DongBoFormTuDongChon()
        {
            if (dgvPhanCa.CurrentRow?.DataBoundItem is not DataRowView drv) return;
            var row = drv.Row;

            if (row.Table.Columns.Contains("MaNV") && row["MaNV"] != DBNull.Value)
                cboNhanVien.SelectedValue = row["MaNV"].ToString();
            if (row.Table.Columns.Contains("MaCa") && row["MaCa"] != DBNull.Value)
                cboCaLamViec.SelectedValue = row["MaCa"].ToString();
            if (row.Table.Columns.Contains("NgayLamViec") && row["NgayLamViec"] is DateTime d)
                dtpNgayLamViec.Value = d;
            if (row.Table.Columns.Contains("GioVao") && row["GioVao"] is DateTime vao)
                dtpGioVao.Value = DateTime.Today.Add(vao.TimeOfDay);
            if (row.Table.Columns.Contains("GioRa") && row["GioRa"] is DateTime ra)
                dtpGioRa.Value = DateTime.Today.Add(ra.TimeOfDay);
            if (row.Table.Columns.Contains("NguonNhap") && row["NguonNhap"] != DBNull.Value)
                txtNguonNhap.Text = row["NguonNhap"].ToString() ?? "Form/Excel";
            if (row.Table.Columns.Contains("TrangThai") && row["TrangThai"] != DBNull.Value)
            {
                int idx = cboTrangThai.FindStringExact(row["TrangThai"].ToString() ?? "");
                if (idx >= 0) cboTrangThai.SelectedIndex = idx;
            }
        }

        private void BtnThemDong_Click(object? sender, EventArgs e)
        {
            EnsureGridSchema();

            string maNV = cboNhanVien.SelectedValue?.ToString()?.Trim() ?? "";
            string maCa = cboCaLamViec.SelectedValue?.ToString()?.Trim() ?? "";
            string hoTen = (cboNhanVien.SelectedItem as DataRowView)?["DisplayText"]?.ToString() ?? maNV;
            DateTime ngay = dtpNgayLamViec.Value.Date;
            DateTime gioVao = ngay.Add(dtpGioVao.Value.TimeOfDay);
            DateTime gioRa = ngay.Add(dtpGioRa.Value.TimeOfDay);

            string loi = gioRa < gioVao ? "Giờ ra nhỏ hơn giờ vào" : "";

            var row = _dtGrid.NewRow();
            row["NgayLamViec"] = ngay;
            row["MaCa"] = maCa;
            row["MaNV"] = maNV;
            row["HoTen"] = hoTen;
            row["GioVao"] = gioVao;
            row["GioRa"] = gioRa;
            row["NguonNhap"] = string.IsNullOrWhiteSpace(txtNguonNhap.Text) ? "Form" : txtNguonNhap.Text.Trim();
            row["TrangThai"] = string.IsNullOrEmpty(loi) ? cboTrangThai.Text : "Lỗi";
            row["Loi"] = loi;

            _dtGrid.Rows.InsertAt(row, 0);
            dgvPhanCa.DataSource = _dtGrid;
            FormatGrid();
            HighlightRows();
            CapNhatStatus();
        }

        private void BtnNapExcel_Click(object? sender, EventArgs e)
        {
            var path = ChonFileExcel("Chọn file Excel phân ca / chấm công");
            if (path is null) return;

            try
            {
                var bytes = ReadAllBytesShared(path);
                using var ms = new MemoryStream(bytes);
                using var wb = new XLWorkbook(ms);
                var ws = wb.Worksheet(1);
                int lastRow = ws.LastRowUsed()?.RowNumber() ?? 1;

                EnsureGridSchema();
                _dtGrid.Rows.Clear();

                for (int r = 2; r <= lastRow; r++)
                {
                    string maCa = ws.Cell(r, 2).GetString().Trim();
                    string maNV = ws.Cell(r, 3).GetString().Trim();
                    bool ngayOk = TryParseDate(ws.Cell(r, 1), out var ngay);
                    if (!ngayOk && string.IsNullOrWhiteSpace(maCa) && string.IsNullOrWhiteSpace(maNV))
                        continue;

                    DateTime baseDate = ngayOk ? ngay.Date : DateTime.Today;
                    DateTime? gioVao = TryParseDateTime(ws.Cell(r, 4), baseDate, out var vao) ? vao : null;
                    DateTime? gioRa = TryParseDateTime(ws.Cell(r, 5), baseDate, out var ra) ? ra : null;

                    var errs = new List<string>();
                    if (!ngayOk) errs.Add("Ngày làm việc sai");
                    if (string.IsNullOrWhiteSpace(maCa)) errs.Add("Thiếu MaCa");
                    if (string.IsNullOrWhiteSpace(maNV)) errs.Add("Thiếu MaNV");
                    if (gioVao.HasValue && gioRa.HasValue && gioRa < gioVao) errs.Add("Giờ ra < giờ vào");

                    var row = _dtGrid.NewRow();
                    row["NgayLamViec"] = baseDate;
                    row["MaCa"] = maCa;
                    row["MaNV"] = maNV;
                    row["HoTen"] = maNV;
                    row["GioVao"] = (object?)gioVao ?? DBNull.Value;
                    row["GioRa"] = (object?)gioRa ?? DBNull.Value;
                    row["NguonNhap"] = "Excel";
                    row["TrangThai"] = errs.Count == 0 ? "Chờ lưu" : "Lỗi";
                    row["Loi"] = string.Join("; ", errs);
                    _dtGrid.Rows.Add(row);
                }

                dgvPhanCa.DataSource = _dtGrid;
                FormatGrid();
                HighlightRows();
                CapNhatStatus();
                MessageBox.Show($"Đã nạp {_dtGrid.Rows.Count} dòng từ Excel.", "Hoàn tất");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi nạp Excel: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnThemExcel_Click(object? sender, EventArgs e)
        {
            if (_dtGrid.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để thêm vào Excel.", "Thông báo");
                return;
            }

            var path = ChonFileExcel("Chọn file Excel có sẵn để ghi thêm");
            if (path is null) return;

            try
            {
                var inputBytes = ReadAllBytesShared(path);
                byte[] outputBytes;

                using (var inMs = new MemoryStream(inputBytes))
                using (var wb = new XLWorkbook(inMs))
                {
                    var ws = wb.Worksheet(1);

                    int lastRow = ws.LastRowUsed()?.RowNumber() ?? 1;
                    int nextRow = lastRow + 1;

                    if (lastRow == 1 && string.IsNullOrWhiteSpace(ws.Cell(1, 1).GetString()))
                    {
                        string[] headers = { "NgayLamViec", "MaCa", "MaNV", "GioVao", "GioRa", "NguonNhap", "TrangThai", "Loi" };
                        for (int c = 0; c < headers.Length; c++)
                        {
                            ws.Cell(1, c + 1).Value = headers[c];
                            ws.Cell(1, c + 1).Style.Font.Bold = true;
                        }
                        nextRow = 2;
                    }

                    foreach (DataRow row in _dtGrid.Rows)
                    {
                        if (row["NgayLamViec"] is DateTime d)
                        {
                            ws.Cell(nextRow, 1).Value = d;
                            ws.Cell(nextRow, 1).Style.DateFormat.Format = "yyyy-MM-dd";
                        }
                        ws.Cell(nextRow, 2).Value = row["MaCa"]?.ToString() ?? "";
                        ws.Cell(nextRow, 3).Value = row["MaNV"]?.ToString() ?? "";

                        if (row["GioVao"] is DateTime vao)
                        {
                            ws.Cell(nextRow, 4).Value = vao;
                            ws.Cell(nextRow, 4).Style.DateFormat.Format = "yyyy-MM-dd HH:mm";
                        }
                        if (row["GioRa"] is DateTime ra)
                        {
                            ws.Cell(nextRow, 5).Value = ra;
                            ws.Cell(nextRow, 5).Style.DateFormat.Format = "yyyy-MM-dd HH:mm";
                        }

                        ws.Cell(nextRow, 6).Value = row.Table.Columns.Contains("NguonNhap") ? row["NguonNhap"]?.ToString() ?? "" : "";
                        ws.Cell(nextRow, 7).Value = row["TrangThai"]?.ToString() ?? "";
                        ws.Cell(nextRow, 8).Value = row.Table.Columns.Contains("Loi") ? row["Loi"]?.ToString() ?? "" : "";
                        nextRow++;
                    }

                    using var outMs = new MemoryStream();
                    wb.SaveAs(outMs);
                    outputBytes = outMs.ToArray();
                }

                File.WriteAllBytes(path, outputBytes);
                MessageBox.Show($"Đã thêm {_dtGrid.Rows.Count} dòng vào:\n{path}", "Hoàn tất");
            }
            catch (IOException)
            {
                MessageBox.Show("File Excel đang mở. Hãy đóng Excel rồi thử lại.", "File bị khóa");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi ghi thêm Excel: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnXuatExcel_Click(object? sender, EventArgs e)
        {
            if (_dtGrid.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất Excel.", "Thông báo");
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "Excel Files|*.xlsx",
                FileName = $"PhanCa_ChamCong_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                using var wb = new XLWorkbook();
                var ws = wb.Worksheets.Add("PhanCa_ChamCong");

                string[] headers = { "NgayLamViec", "MaCa", "MaNV", "GioVao", "GioRa", "NguonNhap", "TrangThai", "Loi" };
                for (int c = 0; c < headers.Length; c++)
                {
                    ws.Cell(1, c + 1).Value = headers[c];
                    ws.Cell(1, c + 1).Style.Font.Bold = true;
                }

                int rIdx = 2;
                foreach (DataRow row in _dtGrid.Rows)
                {
                    if (row["NgayLamViec"] is DateTime d) { ws.Cell(rIdx, 1).Value = d; ws.Cell(rIdx, 1).Style.DateFormat.Format = "yyyy-MM-dd"; }
                    ws.Cell(rIdx, 2).Value = row["MaCa"]?.ToString() ?? "";
                    ws.Cell(rIdx, 3).Value = row["MaNV"]?.ToString() ?? "";
                    if (row["GioVao"] is DateTime vao) { ws.Cell(rIdx, 4).Value = vao; ws.Cell(rIdx, 4).Style.DateFormat.Format = "yyyy-MM-dd HH:mm"; }
                    if (row["GioRa"] is DateTime ra) { ws.Cell(rIdx, 5).Value = ra; ws.Cell(rIdx, 5).Style.DateFormat.Format = "yyyy-MM-dd HH:mm"; }
                    ws.Cell(rIdx, 6).Value = row.Table.Columns.Contains("NguonNhap") ? row["NguonNhap"]?.ToString() ?? "" : "";
                    ws.Cell(rIdx, 7).Value = row["TrangThai"]?.ToString() ?? "";
                    ws.Cell(rIdx, 8).Value = row.Table.Columns.Contains("Loi") ? row["Loi"]?.ToString() ?? "" : "";
                    rIdx++;
                }

                ws.Columns().AdjustToContents();
                wb.SaveAs(sfd.FileName);
                MessageBox.Show($"Đã xuất Excel thành công:\n{sfd.FileName}", "Hoàn tất");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi xuất Excel: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnLuuDB_Click(object? sender, EventArgs e)
        {
            EnsureGridSchema();

            if (_dtGrid.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu phân ca / chấm công để lưu.", "Thông báo");
                return;
            }

            const string mergeSql = @"
                MERGE dbo.PhanCa_ChamCong AS t
                USING (SELECT @Ngay AS NgayLamViec, @MaCa AS MaCa, @MaNV AS MaNV) AS s
                ON t.NgayLamViec = s.NgayLamViec AND t.MaCa = s.MaCa AND t.MaNV = s.MaNV
                WHEN MATCHED THEN
                    UPDATE SET GioVao = @GioVao, GioRa = @GioRa, NguonNhap = @NguonNhap, TrangThai = @TrangThai
                WHEN NOT MATCHED THEN
                    INSERT (NgayLamViec, MaCa, MaNV, GioVao, GioRa, NguonNhap, TrangThai)
                    VALUES (@Ngay, @MaCa, @MaNV, @GioVao, @GioRa, @NguonNhap, @TrangThai);";

            try
            {
                using var conn = new SqlConnection(_connStr);
                conn.Open();
                using var tx = conn.BeginTransaction();

                var validNV = LoadLookupSet(conn, tx, "SELECT MaNV FROM dbo.NhanVien");
                var validCa = LoadLookupSet(conn, tx, "SELECT MaCa FROM dbo.CaLamViec");

                int saved = 0;
                int skipped = 0;
                var badKeys = new List<string>();

                foreach (DataRow row in _dtGrid.Rows)
                {
                    string maNV = row["MaNV"]?.ToString()?.Trim() ?? "";
                    string maCa = row["MaCa"]?.ToString()?.Trim() ?? "";
                    DateTime ngay = row["NgayLamViec"] is DateTime d ? d.Date : dtpNgayLamViec.Value.Date;
                    DateTime? gioVao = row["GioVao"] == DBNull.Value ? null : Convert.ToDateTime(row["GioVao"]);
                    DateTime? gioRa = row["GioRa"] == DBNull.Value ? null : Convert.ToDateTime(row["GioRa"]);
                    string nguon = row.Table.Columns.Contains("NguonNhap") && row["NguonNhap"] != DBNull.Value
                        ? row["NguonNhap"].ToString()!
                        : (string.IsNullOrWhiteSpace(txtNguonNhap.Text) ? "Form/Excel" : txtNguonNhap.Text.Trim());
                    string trangThai = row.Table.Columns.Contains("TrangThai") && row["TrangThai"] != DBNull.Value
                        ? row["TrangThai"].ToString()!
                        : cboTrangThai.Text;

                    var errs = new List<string>();
                    if (string.IsNullOrWhiteSpace(maNV)) errs.Add("Thiếu MaNV");
                    else if (!validNV.Contains(maNV)) errs.Add($"MaNV '{maNV}' không tồn tại");

                    if (string.IsNullOrWhiteSpace(maCa)) errs.Add("Thiếu MaCa");
                    else if (!validCa.Contains(maCa)) errs.Add($"MaCa '{maCa}' không tồn tại");

                    if (gioVao.HasValue && gioRa.HasValue && gioRa < gioVao)
                        errs.Add("Giờ ra nhỏ hơn giờ vào");

                    if (errs.Count > 0)
                    {
                        skipped++;
                        row["TrangThai"] = "Lỗi FK";
                        row["Loi"] = string.Join("; ", errs);
                        badKeys.AddRange(errs);
                        continue;
                    }

                    string finalStatus = trangThai is "Lỗi FK" or "Lỗi" ? "Đã đối soát" : trangThai;

                    using var cmd = new SqlCommand(mergeSql, conn, tx);
                    cmd.Parameters.Add("@Ngay", SqlDbType.Date).Value = ngay;
                    cmd.Parameters.Add("@MaCa", SqlDbType.VarChar, 20).Value = maCa;
                    cmd.Parameters.Add("@MaNV", SqlDbType.VarChar, 20).Value = maNV;
                    cmd.Parameters.Add("@GioVao", SqlDbType.DateTime2).Value = (object?)gioVao ?? DBNull.Value;
                    cmd.Parameters.Add("@GioRa", SqlDbType.DateTime2).Value = (object?)gioRa ?? DBNull.Value;
                    cmd.Parameters.Add("@NguonNhap", SqlDbType.NVarChar, 50).Value = nguon;
                    cmd.Parameters.Add("@TrangThai", SqlDbType.NVarChar, 30).Value = finalStatus;
                    saved += cmd.ExecuteNonQuery();

                    row["TrangThai"] = finalStatus;
                    row["Loi"] = "";
                }

                tx.Commit();
                HighlightRows();
                CapNhatStatus();

                string msg = $"Đã lưu {saved} dòng vào SQL Server. Bỏ qua {skipped} dòng.";
                if (badKeys.Count > 0)
                    msg += "\nLỗi: " + string.Join(", ", badKeys.Distinct());
                MessageBox.Show(msg, "Kết quả lưu");

                if (saved > 0 && skipped == 0)
                    TaiDanhSach();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi lưu SQL Server: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static HashSet<string> LoadLookupSet(SqlConnection conn, SqlTransaction tx, string sql)
        {
            var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using var cmd = new SqlCommand(sql, conn, tx);
            using var rd = cmd.ExecuteReader();
            while (rd.Read())
                set.Add(rd.GetString(0).Trim());
            return set;
        }

        private void BtnMoChotCa_Click(object? sender, EventArgs e)
        {
            using var frm = new FrmPhieuChotCa(
                _connStr,
                dtpNgayLamViec.Value.Date,
                cboCaLamViec.SelectedValue?.ToString() ?? "");
            frm.ShowDialog(this);
        }

        private void HighlightRows()
        {
            foreach (DataGridViewRow gridRow in dgvPhanCa.Rows)
            {
                if (gridRow.DataBoundItem is not DataRowView drv) continue;
                string loi = drv.Row.Table.Columns.Contains("Loi") ? drv.Row["Loi"]?.ToString() ?? "" : "";
                gridRow.DefaultCellStyle.BackColor = string.IsNullOrEmpty(loi) ? Color.White : Color.MistyRose;
            }
        }

        private void CapNhatStatus()
        {
            int total = _dtGrid.Rows.Count;
            int err = 0;
            foreach (DataRow r in _dtGrid.Rows)
            {
                string loi = r.Table.Columns.Contains("Loi") ? r["Loi"]?.ToString() ?? "" : "";
                if (!string.IsNullOrEmpty(loi)) err++;
            }
            lblStatus.Text = $"Tổng: {total} | Hợp lệ: {total - err} | Lỗi: {err}";
        }

        private static byte[] ReadAllBytesShared(string path)
        {
            using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var ms = new MemoryStream();
            fs.CopyTo(ms);
            return ms.ToArray();
        }

        private static string? ChonFileExcel(string title)
        {
            using var ofd = new OpenFileDialog
            {
                Filter = "Excel Files|*.xlsx",
                Title = title
            };
            return ofd.ShowDialog() == DialogResult.OK ? ofd.FileName : null;
        }

        private static bool TryParseDate(IXLCell cell, out DateTime date)
        {
            date = DateTime.Today;
            if (cell.IsEmpty()) return false;
            if (cell.DataType == XLDataType.DateTime) { date = cell.GetDateTime().Date; return true; }
            if (cell.DataType == XLDataType.Number && cell.TryGetValue(out double d)) { date = DateTime.FromOADate(d).Date; return true; }
            string raw = cell.GetString().Trim();
            return DateTime.TryParse(raw, CultureInfo.CurrentCulture, DateTimeStyles.None, out date) ||
                   DateTime.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.None, out date);
        }

        private static bool TryParseDateTime(IXLCell cell, DateTime baseDate, out DateTime result)
        {
            result = baseDate;
            if (cell.IsEmpty()) return false;
            if (cell.DataType == XLDataType.DateTime)
            {
                var dt = cell.GetDateTime();
                result = dt.Date == DateTime.MinValue.Date ? baseDate.Add(dt.TimeOfDay) : dt;
                return true;
            }
            if (cell.DataType == XLDataType.TimeSpan) { result = baseDate.Add(cell.GetTimeSpan()); return true; }
            if (cell.DataType == XLDataType.Number && cell.TryGetValue(out double d))
            {
                var dt = DateTime.FromOADate(d);
                result = d < 1 ? baseDate.Add(dt.TimeOfDay) : dt;
                return true;
            }
            string raw = cell.GetString().Trim();
            if (TimeSpan.TryParse(raw, CultureInfo.InvariantCulture, out var ts)) { result = baseDate.Add(ts); return true; }
            return DateTime.TryParse(raw, CultureInfo.CurrentCulture, DateTimeStyles.None, out result) ||
                   DateTime.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.None, out result);
        }
    }
}