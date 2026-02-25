using ooj;
using System;
using System.Windows.Forms;

namespace demo  // Измените на ваш namespace, если другой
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
            Application.Run(new Form1());  // Запускаем форму авторизации
        }
    }
}
