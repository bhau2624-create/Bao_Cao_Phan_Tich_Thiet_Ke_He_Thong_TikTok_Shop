#nullable enable
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using ClosedXML.Excel;
using Microsoft.Data.SqlClient;

namespace TH4_ERD_ModuleNhapLieu.Forms
{
    public sealed class FrmDangKyGioLam : Form
    {
        private readonly string _connStr;

        private readonly ComboBox cboNV = new() { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly DateTimePicker dtpNgayDangKy = new() { Format = DateTimePickerFormat.Short };
        private readonly ComboBox cboCa = new() { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly DateTimePicker dtpBatDau = new() { Format = DateTimePickerFormat.Time, ShowUpDown = true };
        private readonly DateTimePicker dtpKetThuc = new() { Format = DateTimePickerFormat.Time, ShowUpDown = true };
        private readonly NumericUpDown numHeSo = new() { DecimalPlaces = 2, Increment = 0.25m, Minimum = 1.00m, Maximum = 4.00m, Value = 1.50m };
        private readonly TextBox txtLyDo = new();

        private readonly Button btnLuu = new() { Text = "Lưu đăng ký" };
        private readonly Button btnDuyet = new() { Text = "Duyệt" };
        private readonly Button btnTuChoi = new() { Text = "Từ chối" };
        private readonly Button btnNapExcel = new() { Text = "Nạp Excel" };
        private readonly Button btnXuatExcel = new() { Text = "Xuất Excel" };

        private readonly DateTimePicker dtpTuNgay = new() { Format = DateTimePickerFormat.Short };
        private readonly DateTimePicker dtpDenNgay = new() { Format = DateTimePickerFormat.Short };
        private readonly Button btnLoc = new() { Text = "Lọc" };

        private readonly DataGridView dgvDangKy = new()
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect
        };

        public FrmDangKyGioLam(string connStr, DateTime ngayMacDinh, string maCaMacDinh = "", string maNVMacDinh = "")
        {
            _connStr = connStr;

            Text = "Đăng ký giờ làm (DangKyGioLam)";
            ClientSize = new Size(1220, 560);
            StartPosition = FormStartPosition.CenterParent;

            dtpNgayDangKy.Value = ngayMacDinh;
            dtpTuNgay.Value = ngayMacDinh.AddDays(-7);
            dtpDenNgay.Value = ngayMacDinh.AddDays(7);
            dtpBatDau.Value = DateTime.Today.AddHours(17).AddMinutes(30);
            dtpKetThuc.Value = DateTime.Today.AddHours(20).AddMinutes(30);

            var split = new SplitContainer
            {
                Location = new Point(0, 0),
                Size = new Size(1220, 560),
                Dock = DockStyle.Fill,
                Panel1MinSize = 180,
                Panel2MinSize = 240
            };

            var pnlLeft = new Panel { Dock = DockStyle.Fill, Padding = new Padding(14) };

            int y = 12;
            void AddField(string text, Control ctrl)
            {
                pnlLeft.Controls.Add(new Label { Text = text, Location = new Point(12, y), Size = new Size(280, 20) });
                ctrl.Location = new Point(12, y + 22);
                ctrl.Size = new Size(286, 28);
                pnlLeft.Controls.Add(ctrl);
                y += 58;
            }

            AddField("Nhân viên (MaNV)", cboNV);
            AddField("Ngày đăng ký", dtpNgayDangKy);
            AddField("Ca làm việc (MaCa)", cboCa);
            AddField("Giờ bắt đầu", dtpBatDau);
            AddField("Giờ kết thúc", dtpKetThuc);
            AddField("Hệ số tăng ca", numHeSo);
            AddField("Lý do", txtLyDo);

            btnLuu.Location = new Point(12, y + 6);
            btnLuu.Size = new Size(286, 36);
            btnLuu.BackColor = Color.FromArgb(30, 64, 175);
            btnLuu.ForeColor = Color.White;
            btnLuu.FlatStyle = FlatStyle.Flat;
            btnLuu.Click += BtnLuu_Click;
            pnlLeft.Controls.Add(btnLuu);

            var pnlFilter = new Panel { Dock = DockStyle.Top, Height = 48, Padding = new Padding(8) };
            pnlFilter.Controls.Add(new Label { Text = "Từ:", Location = new Point(8, 14), Size = new Size(28, 22) });
            dtpTuNgay.Location = new Point(38, 11); dtpTuNgay.Size = new Size(105, 26);
            pnlFilter.Controls.Add(dtpTuNgay);

            pnlFilter.Controls.Add(new Label { Text = "Đến:", Location = new Point(150, 14), Size = new Size(34, 22) });
            dtpDenNgay.Location = new Point(186, 11); dtpDenNgay.Size = new Size(105, 26);
            pnlFilter.Controls.Add(dtpDenNgay);

            btnLoc.Location = new Point(299, 10); btnLoc.Size = new Size(64, 28);
            btnLoc.Click += (_, _) => TaiDanhSach();
            pnlFilter.Controls.Add(btnLoc);

            btnDuyet.Location = new Point(371, 10); btnDuyet.Size = new Size(74, 28);
            btnDuyet.Click += (_, _) => CapNhatTrangThai("Đã duyệt");
            pnlFilter.Controls.Add(btnDuyet);

            btnTuChoi.Location = new Point(453, 10); btnTuChoi.Size = new Size(80, 28);
            btnTuChoi.Click += (_, _) => CapNhatTrangThai("Từ chối");
            pnlFilter.Controls.Add(btnTuChoi);

            btnNapExcel.Location = new Point(543, 10); btnNapExcel.Size = new Size(96, 28);
            btnNapExcel.Click += BtnNapExcel_Click;
            pnlFilter.Controls.Add(btnNapExcel);

            btnXuatExcel.Location = new Point(647, 10); btnXuatExcel.Size = new Size(98, 28);
            btnXuatExcel.Click += BtnXuatExcel_Click;
            pnlFilter.Controls.Add(btnXuatExcel);

            split.Panel1.Controls.Add(pnlLeft);
            split.Panel2.Controls.Add(dgvDangKy);
            split.Panel2.Controls.Add(pnlFilter);
            Controls.Add(split);

            Shown += (_, _) =>
            {
                int maxLeft = Math.Max(split.Panel1MinSize, split.Width - split.Panel2MinSize);
                split.SplitterDistance = Math.Clamp(320, split.Panel1MinSize, maxLeft);
            };

            Load += (_, _) =>
            {
                TaiDanhMuc(maCaMacDinh, maNVMacDinh);
                TaiDanhSach();
            };
        }

        private void TaiDanhMuc(string maCaMacDinh, string maNVMacDinh)
        {
            try
            {
                using var conn = new SqlConnection(_connStr);
                using (var daNV = new SqlDataAdapter("SELECT MaNV, MaNV + ' - ' + HoTen AS DisplayText FROM dbo.NhanVien ORDER BY MaNV", conn))
                {
                    var dt = new DataTable();
                    daNV.Fill(dt);
                    cboNV.DataSource = dt;
                    cboNV.DisplayMember = "DisplayText";
                    cboNV.ValueMember = "MaNV";
                    if (!string.IsNullOrWhiteSpace(maNVMacDinh)) cboNV.SelectedValue = maNVMacDinh;
                }

                using (var daCa = new SqlDataAdapter("SELECT MaCa, MaCa + ' - ' + TenCa AS DisplayText FROM dbo.CaLamViec ORDER BY MaCa", conn))
                {
                    var dt = new DataTable();
                    daCa.Fill(dt);
                    cboCa.DataSource = dt;
                    cboCa.DisplayMember = "DisplayText";
                    cboCa.ValueMember = "MaCa";
                    if (!string.IsNullOrWhiteSpace(maCaMacDinh)) cboCa.SelectedValue = maCaMacDinh;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải danh mục: {ex.Message}");
            }
        }

        private void BtnLuu_Click(object? sender, EventArgs e)
        {
            string maNV = cboNV.SelectedValue?.ToString() ?? "";
            string maCa = cboCa.SelectedValue?.ToString() ?? "";
            var start = dtpBatDau.Value.TimeOfDay;
            var end = dtpKetThuc.Value.TimeOfDay;

            if (string.IsNullOrWhiteSpace(maNV) || string.IsNullOrWhiteSpace(maCa))
            {
                MessageBox.Show("Chọn đầy đủ Nhân viên và Ca làm việc.");
                return;
            }
            if (end <= start)
            {
                MessageBox.Show("Giờ kết thúc phải lớn hơn giờ bắt đầu.");
                return;
            }

            try
            {
                using var conn = new SqlConnection(_connStr);
                const string sql = @"
                    INSERT INTO dbo.DangKyGioLam
                        (MaNV, NgayDangKy, MaCa, GioBatDau, GioKetThuc, HeSoTangCa, LyDo, TrangThai)
                    VALUES
                        (@MaNV, @Ngay, @MaCa, @Start, @End, @HeSo, @LyDo, N'Chờ duyệt');";

                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.Add("@MaNV", SqlDbType.VarChar, 20).Value = maNV;
                cmd.Parameters.Add("@Ngay", SqlDbType.Date).Value = dtpNgayDangKy.Value.Date;
                cmd.Parameters.Add("@MaCa", SqlDbType.VarChar, 20).Value = maCa;
                cmd.Parameters.Add("@Start", SqlDbType.Time).Value = start;
                cmd.Parameters.Add("@End", SqlDbType.Time).Value = end;

                var pHeSo = cmd.Parameters.Add("@HeSo", SqlDbType.Decimal);
                pHeSo.Precision = 4;
                pHeSo.Scale = 2;
                pHeSo.Value = numHeSo.Value;

                cmd.Parameters.Add("@LyDo", SqlDbType.NVarChar, 255).Value =
                    string.IsNullOrWhiteSpace(txtLyDo.Text) ? DBNull.Value : txtLyDo.Text.Trim();

                conn.Open();
                cmd.ExecuteNonQuery();

                txtLyDo.Clear();
                TaiDanhSach();
                MessageBox.Show("Đã lưu đăng ký giờ làm.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi lưu đăng ký: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnNapExcel_Click(object? sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Filter = "Excel Files|*.xlsx",
                Title = "Chọn file Excel đăng ký giờ làm"
            };
            if (ofd.ShowDialog() != DialogResult.OK) return;

            try
            {
                var rows = DocExcelDangKy(ofd.FileName);
                if (rows.Count == 0)
                {
                    MessageBox.Show("File Excel không có dòng dữ liệu hợp lệ.");
                    return;
                }

                const string sql = @"
                    INSERT INTO dbo.DangKyGioLam
                        (MaNV, NgayDangKy, MaCa, GioBatDau, GioKetThuc, HeSoTangCa, LyDo, TrangThai)
                    VALUES
                        (@MaNV, @Ngay, @MaCa, @Start, @End, @HeSo, @LyDo, @TrangThai);";

                using var conn = new SqlConnection(_connStr);
                conn.Open();
                using var tx = conn.BeginTransaction();

                int inserted = 0;
                int skipped = 0;
                var errors = new List<string>();

                for (int i = 0; i < rows.Count; i++)
                {
                    var r = rows[i];
                    if (string.IsNullOrWhiteSpace(r.MaNV) || string.IsNullOrWhiteSpace(r.MaCa) || r.KetThuc <= r.BatDau)
                    {
                        skipped++;
                        errors.Add($"Dòng {r.ExcelRow}: thiếu MaNV/MaCa hoặc giờ kết thúc <= giờ bắt đầu");
                        continue;
                    }

                    try
                    {
                        using var cmd = new SqlCommand(sql, conn, tx);
                        cmd.Parameters.Add("@MaNV", SqlDbType.VarChar, 20).Value = r.MaNV;
                        cmd.Parameters.Add("@Ngay", SqlDbType.Date).Value = r.NgayDangKy.Date;
                        cmd.Parameters.Add("@MaCa", SqlDbType.VarChar, 20).Value = r.MaCa;
                        cmd.Parameters.Add("@Start", SqlDbType.Time).Value = r.BatDau;
                        cmd.Parameters.Add("@End", SqlDbType.Time).Value = r.KetThuc;

                        var pHeSo = cmd.Parameters.Add("@HeSo", SqlDbType.Decimal);
                        pHeSo.Precision = 4;
                        pHeSo.Scale = 2;
                        pHeSo.Value = r.HeSoTangCa;

                        cmd.Parameters.Add("@LyDo", SqlDbType.NVarChar, 255).Value =
                            string.IsNullOrWhiteSpace(r.LyDo) ? DBNull.Value : r.LyDo;
                        cmd.Parameters.Add("@TrangThai", SqlDbType.NVarChar, 30).Value =
                            string.IsNullOrWhiteSpace(r.TrangThai) ? "Chờ duyệt" : r.TrangThai;

                        inserted += cmd.ExecuteNonQuery();
                    }
                    catch (Exception rowEx)
                    {
                        skipped++;
                        errors.Add($"Dòng {r.ExcelRow}: {rowEx.Message}");
                    }
                }

                tx.Commit();
                TaiDanhSach();

                string msg = $"Đã nạp {inserted} dòng vào SQL Server. Bỏ qua {skipped} dòng.";
                if (errors.Count > 0)
                    msg += "\n" + string.Join("\n", errors.GetRange(0, Math.Min(5, errors.Count)));
                MessageBox.Show(msg, "Kết quả nạp Excel");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi nạp Excel: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private sealed class DangKyExcelRow
        {
            public int ExcelRow { get; set; }
            public string MaNV { get; set; } = "";
            public DateTime NgayDangKy { get; set; }
            public string MaCa { get; set; } = "";
            public TimeSpan BatDau { get; set; }
            public TimeSpan KetThuc { get; set; }
            public decimal HeSoTangCa { get; set; } = 1.50m;
            public string LyDo { get; set; } = "";
            public string TrangThai { get; set; } = "Chờ duyệt";
        }

        private static List<DangKyExcelRow> DocExcelDangKy(string path)
        {
            var list = new List<DangKyExcelRow>();

            using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var ms = new MemoryStream();
            fs.CopyTo(ms);
            ms.Position = 0;

            using var wb = new XLWorkbook(ms);
            var ws = wb.Worksheet(1);
            int lastRow = ws.LastRowUsed()?.RowNumber() ?? 1;

            for (int r = 2; r <= lastRow; r++)
            {
                string maNV = ws.Cell(r, 1).GetString().Trim();
                string ngayRaw = ws.Cell(r, 2).GetString().Trim();
                string maCa = ws.Cell(r, 3).GetString().Trim();
                string bdRaw = ws.Cell(r, 4).GetString().Trim();
                string ktRaw = ws.Cell(r, 5).GetString().Trim();
                string heSoRaw = ws.Cell(r, 6).GetString().Trim();
                string lyDo = ws.Cell(r, 7).GetString().Trim();
                string trangThai = ws.Cell(r, 8).GetString().Trim();

                if (string.IsNullOrWhiteSpace(maNV) && string.IsNullOrWhiteSpace(maCa) && string.IsNullOrWhiteSpace(ngayRaw))
                    continue;

                DateTime ngay = DateTime.TryParse(ngayRaw, out var d) ? d.Date : DateTime.Today;
                TimeSpan batDau = DateTime.TryParse(bdRaw, out var t1) ? t1.TimeOfDay : TimeSpan.Zero;
                TimeSpan ketThuc = DateTime.TryParse(ktRaw, out var t2) ? t2.TimeOfDay : TimeSpan.Zero;
                decimal heSo = decimal.TryParse(heSoRaw, out var h) ? Math.Clamp(h, 1.00m, 4.00m) : 1.50m;

                list.Add(new DangKyExcelRow
                {
                    ExcelRow = r,
                    MaNV = maNV,
                    NgayDangKy = ngay,
                    MaCa = maCa,
                    BatDau = batDau,
                    KetThuc = ketThuc,
                    HeSoTangCa = heSo,
                    LyDo = lyDo,
                    TrangThai = string.IsNullOrWhiteSpace(trangThai) ? "Chờ duyệt" : trangThai
                });
            }

            return list;
        }

        private void BtnXuatExcel_Click(object? sender, EventArgs e)
        {
            if (dgvDangKy.DataSource is not DataTable dt || dt.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu đăng ký để xuất Excel.");
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "Excel Files|*.xlsx",
                FileName = $"DangKyGioLam_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                using var wb = new XLWorkbook();
                var ws = wb.Worksheets.Add("DangKyGioLam");

                for (int c = 0; c < dt.Columns.Count; c++)
                {
                    ws.Cell(1, c + 1).Value = dt.Columns[c].ColumnName;
                    ws.Cell(1, c + 1).Style.Font.Bold = true;
                }

                for (int r = 0; r < dt.Rows.Count; r++)
                {
                    for (int c = 0; c < dt.Columns.Count; c++)
                    {
                        var val = dt.Rows[r][c];
                        if (val == DBNull.Value) continue;

                        if (val is DateTime d)
                        {
                            ws.Cell(r + 2, c + 1).Value = d;
                            ws.Cell(r + 2, c + 1).Style.DateFormat.Format = "yyyy-MM-dd";
                        }
                        else if (val is TimeSpan ts)
                        {
                            ws.Cell(r + 2, c + 1).Value = ts.ToString(@"hh\:mm");
                        }
                        else
                        {
                            ws.Cell(r + 2, c + 1).Value = XLCellValue.FromObject(val);
                        }
                    }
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

        private void TaiDanhSach()
        {
            try
            {
                using var conn = new SqlConnection(_connStr);
                const string sql = @"
                    SELECT dk.MaDangKy, dk.MaNV, nv.HoTen, dk.NgayDangKy, dk.MaCa,
                           dk.GioBatDau, dk.GioKetThuc, dk.HeSoTangCa, dk.LyDo, dk.TrangThai
                    FROM dbo.DangKyGioLam dk
                    INNER JOIN dbo.NhanVien nv ON dk.MaNV = nv.MaNV
                    WHERE dk.NgayDangKy BETWEEN @TuNgay AND @DenNgay
                    ORDER BY dk.NgayDangKy DESC, dk.MaDangKy DESC;";

                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.Add("@TuNgay", SqlDbType.Date).Value = dtpTuNgay.Value.Date;
                cmd.Parameters.Add("@DenNgay", SqlDbType.Date).Value = dtpDenNgay.Value.Date;

                using var da = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                da.Fill(dt);
                dgvDangKy.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải danh sách: {ex.Message}");
            }
        }

        private void CapNhatTrangThai(string trangThai)
        {
            if (dgvDangKy.CurrentRow?.DataBoundItem is not DataRowView row)
            {
                MessageBox.Show("Hãy chọn một dòng đăng ký trong bảng.");
                return;
            }

            int maDangKy = Convert.ToInt32(row["MaDangKy"]);
            try
            {
                using var conn = new SqlConnection(_connStr);
                using var cmd = new SqlCommand(
                    "UPDATE dbo.DangKyGioLam SET TrangThai = @TrangThai WHERE MaDangKy = @Id", conn);
                cmd.Parameters.Add("@TrangThai", SqlDbType.NVarChar, 30).Value = trangThai;
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = maDangKy;

                conn.Open();
                cmd.ExecuteNonQuery();
                TaiDanhSach();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi cập nhật trạng thái: {ex.Message}");
            }
        }
    }
}