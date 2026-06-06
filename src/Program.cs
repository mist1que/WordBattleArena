using System;
using System.IO;
using System.Windows.Forms;
using WordMasterArena.Forms;
using WordMasterArena.Managers;

namespace WordMasterArena
{
    // =====================================================
    // ТОЧКА ВХОДУ У ПРОГРАМУ
    // =====================================================
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Визначаємо базовий шлях (папка з exe)
            string basePath = AppDomain.CurrentDomain.BaseDirectory;

            // Ініціалізуємо менеджер збереження
            var saveManager = new SaveManager(basePath);

            // Запускаємо форму входу
            Application.Run(new LoginForm(saveManager));
        }
    }
}
