using System;
using System.Windows.Forms;

namespace TheyreWatching // Проверь, чтобы это имя совпадало с тем, что написано в Form1.cs
{
    static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Эти три строки стандартны для Windows Forms
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Эта строка запускает твою форму Form1, где лежит вся логика
            Application.Run(new Form1());
        }
    }
}
