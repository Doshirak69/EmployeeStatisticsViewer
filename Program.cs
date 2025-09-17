using System;
using System.Windows.Forms;
using EmployeeStatsViewer.UI;
using EmployeeStatsViewer.UI.FormServices;
using Microsoft.Extensions.DependencyInjection;

namespace EmployeeStatsViewer
{
    static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            using (var connForm = new FormConnectionDB())
            {
                if (connForm.ShowDialog() != DialogResult.OK)
                {
                   return;
                }
            }
            var services = new ServiceCollection().Configure();

            var provider = services.BuildServiceProvider();

            var CompForm1 = provider.GetRequiredService<MainForm>();

            Application.Run(CompForm1);
        }
    }
}
