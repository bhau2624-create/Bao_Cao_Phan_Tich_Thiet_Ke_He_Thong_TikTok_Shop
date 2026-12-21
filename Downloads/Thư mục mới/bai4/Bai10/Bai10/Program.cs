using System;
using System.Windows.Forms;
using TH4_ERD_ModuleNhapLieu.Forms;

namespace TH4_ERD_ModuleNhapLieu
{
    internal static class Program
    {
        public static string ConnectionString =>
            @"Server=BUIVANHAU\SQLEXPRESS;Database=QLBanHang_ChamCong_TH4;Trusted_Connection=True;TrustServerCertificate=True;";

        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FrmMenuChinh(ConnectionString));
        }
    }
}