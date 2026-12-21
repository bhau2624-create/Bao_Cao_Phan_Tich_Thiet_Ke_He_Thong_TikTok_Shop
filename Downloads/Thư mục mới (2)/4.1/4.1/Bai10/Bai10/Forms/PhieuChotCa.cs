using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace TH4_ERD_ModuleNhapLieu.Forms
{
    public class FrmPhieuChotCa : Form
    {
        private readonly string _connStr;

        private readonly DateTimePicker dtpNgayChot = new();
        private readonly TextBox txtMaCa = new();
        private readonly TextBox txtMaNVChot = new();
        private readonly NumericUpDown numTienMatDauCa = new() { Maximum = 1_000_000_000, DecimalPlaces = 0 };
        private readonly NumericUpDown numTongDonBan = new() { Maximum = 1_000_000 };
        private readonly NumericUpDown numTongTienMat = new() { Maximum = 1_000_000_000 };
        private readonly NumericUpDown numTongCK = new() { Maximum = 1_000_000_000 };
        private readonly CheckBox chkGopSoLieu = new() { Text = "Khóa & gộp số liệu (GopSoLieu)" };
        private readonly Button btnTinhTuDonHang = new() { Text = "Tự tính từ DonHang" };
        private readonly Button btnLuuChotCa = new() { Text = "Lưu Phiếu Chốt Ca" };

        public FrmPhieuChotCa(string connStr, DateTime ngayMacDinh, string maCaMacDinh)
        {
            _connStr = connStr;

            Text = "Chốt ca (PhieuChotCa)";
            ClientSize = new Size(440, 420);
            StartPosition = FormStartPosition.CenterParent;

            dtpNgayChot.Value = ngayMacDinh;
            txtMaCa.Text = maCaMacDinh;

            int y = 16;
            void AddRow(string labelText, Control ctrl)
            {
                var lbl = new Label
                {
                    Text = labelText,
                    Location = new Point(20, y + 4),
                    Size = new Size(160, 22)
                };
                ctrl.Location = new Point(190, y);
                ctrl.Size = new Size(220, 28);
                Controls.Add(lbl);
                Controls.Add(ctrl);
                y += 42;
            }

            AddRow("Ngày chốt", dtpNgayChot);
            AddRow("Mã ca (MaCa)", txtMaCa);
            AddRow("Mã NV chốt", txtMaNVChot);
            AddRow("Tiền mặt đầu ca", numTienMatDauCa);
            AddRow("Tổng đơn bán", numTongDonBan);
            AddRow("Tổng tiền mặt", numTongTienMat);
            AddRow("Tổng chuyển khoản", numTongCK);

            chkGopSoLieu.Location = new Point(190, y);
            chkGopSoLieu.Size = new Size(230, 26);
            Controls.Add(chkGopSoLieu);
            y += 44;

            btnTinhTuDonHang.Location = new Point(20, y);
            btnTinhTuDonHang.Size = new Size(185, 38);
            btnTinhTuDonHang.Click += BtnTinhTuDonHang_Click;

            btnLuuChotCa.Location = new Point(225, y);
            btnLuuChotCa.Size = new Size(185, 38);
            btnLuuChotCa.BackColor = Color.FromArgb(30, 64, 175);
            btnLuuChotCa.ForeColor = Color.White;
            btnLuuChotCa.FlatStyle = FlatStyle.Flat;
            btnLuuChotCa.Click += BtnLuuChotCa_Click;

            Controls.AddRange(new Control[] { btnTinhTuDonHang, btnLuuChotCa });
        }

        private void BtnTinhTuDonHang_Click(object? sender, EventArgs e)
        {
            try
            {
                using var conn = new SqlConnection(_connStr);
                const string sql = @"
                    SELECT COUNT(*), ISNULL(SUM(TongTienHang), 0)
                    FROM DonHang
                    WHERE CAST(NgayLap AS DATE) = @Ngay";

                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.Add("@Ngay", SqlDbType.Date).Value = dtpNgayChot.Value.Date;

                conn.Open();
                using var rd = cmd.ExecuteReader();
                if (rd.Read())
                {
                    numTongDonBan.Value = Math.Min(numTongDonBan.Maximum, Convert.ToDecimal(rd[0]));
                    numTongTienMat.Value = Math.Min(numTongTienMat.Maximum, Convert.ToDecimal(rd[1]));
                    numTongCK.Value = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tính từ DonHang: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnLuuChotCa_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaCa.Text) || string.IsNullOrWhiteSpace(txtMaNVChot.Text))
            {
                MessageBox.Show("Nhập đầy đủ Mã ca và Mã NV chốt.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using var conn = new SqlConnection(_connStr);
                const string sql = @"
                    INSERT INTO PhieuChotCa
                        (NgayChot, MaCa, MaNVChot, TienMatDauCa, TongDonBan, TongTienMat, TongChuyenKhoan, GopSoLieu)
                    VALUES
                        (@Ngay, @MaCa, @MaNV, @DauCa, @Don, @Mat, @CK, @Gop)";

                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.Add("@Ngay", SqlDbType.Date).Value = dtpNgayChot.Value.Date;
                cmd.Parameters.Add("@MaCa", SqlDbType.VarChar, 20).Value = txtMaCa.Text.Trim();
                cmd.Parameters.Add("@MaNV", SqlDbType.VarChar, 20).Value = txtMaNVChot.Text.Trim();
                cmd.Parameters.Add("@DauCa", SqlDbType.Decimal).Value = numTienMatDauCa.Value;
                cmd.Parameters.Add("@Don", SqlDbType.Int).Value = (int)numTongDonBan.Value;
                cmd.Parameters.Add("@Mat", SqlDbType.Decimal).Value = numTongTienMat.Value;
                cmd.Parameters.Add("@CK", SqlDbType.Decimal).Value = numTongCK.Value;
                cmd.Parameters.Add("@Gop", SqlDbType.Bit).Value = chkGopSoLieu.Checked;

                conn.Open();
                cmd.ExecuteNonQuery();

                MessageBox.Show("Đã lưu phiếu chốt ca thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi lưu phiếu chốt ca: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}