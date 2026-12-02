namespace GiaoDien
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new BaoCao());
            Application.Run(new frmSinhVien());
            Application.Run(new frmLopHoc());
            Application.Run(new frmHoSoCaNhan());
        }
    }
}