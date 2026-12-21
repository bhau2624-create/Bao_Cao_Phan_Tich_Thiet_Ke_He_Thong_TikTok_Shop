#nullable enable
using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using ClosedXML.Excel;

namespace TH4_ERD_ModuleNhapLieu.Helpers
{
    public static class ExcelHelper
    {
        public static DataTable? ChonVaDocExcel(string title = "Chọn file Excel")
        {
            using var ofd = new OpenFileDialog
            {
                Title = title,
                Filter = "Excel Workbook (*.xlsx)|*.xlsx",
                Multiselect = false
            };

            if (ofd.ShowDialog() != DialogResult.OK)
                return null;

            return DocFileExcel(ofd.FileName);
        }

        public static DataTable DocFileExcel(string filePath)
        {
            using var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var wb = new XLWorkbook(stream);
            var ws = wb.Worksheet(1);

            var dt = new DataTable();
            var range = ws.RangeUsed();
            if (range == null) return dt;

            int firstRow = range.FirstRow().RowNumber();
            int lastRow = range.LastRow().RowNumber();
            int firstCol = range.FirstColumn().ColumnNumber();
            int lastCol = range.LastColumn().ColumnNumber();

            for (int c = firstCol; c <= lastCol; c++)
            {
                string colName = ws.Cell(firstRow, c).GetString().Trim();
                if (string.IsNullOrEmpty(colName)) colName = $"Col{c}";
                dt.Columns.Add(colName);
            }

            for (int r = firstRow + 1; r <= lastRow; r++)
            {
                bool hasValue = false;
                var row = dt.NewRow();
                for (int c = firstCol; c <= lastCol; c++)
                {
                    string val = ws.Cell(r, c).GetFormattedString().Trim();
                    row[c - firstCol] = val;
                    if (!string.IsNullOrEmpty(val)) hasValue = true;
                }
                if (hasValue) dt.Rows.Add(row);
            }

            return dt;
        }

        public static void XuatDataTableRaExcel(DataTable dt, string sheetName, string defaultFileName)
        {
            using var sfd = new SaveFileDialog
            {
                Title = "Xuất dữ liệu ra Excel",
                Filter = "Excel Workbook (*.xlsx)|*.xlsx",
                FileName = defaultFileName
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add(string.IsNullOrWhiteSpace(sheetName) ? "Sheet1" : sheetName);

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
                    ws.Cell(r + 2, c + 1).Value = val == DBNull.Value ? "" : XLCellValue.FromObject(val);
                }
            }

            ws.Columns().AdjustToContents();
            wb.SaveAs(sfd.FileName);
            MessageBox.Show("Đã xuất file Excel thành công.", "Hoàn tất");
        }
    }
}