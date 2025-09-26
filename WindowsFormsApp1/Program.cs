using System;
using System.Windows.Forms;

namespace PartnerManagementSystem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Сначала показываем логин форму
            LoginForm loginForm = new LoginForm();
            if (loginForm.ShowDialog() == DialogResult.OK)
            {
                // Если авторизация успешна - запускаем главную форму
                MainForm mainForm = new MainForm(loginForm.UserRole, loginForm.UserId, loginForm.UserName);
                Application.Run(mainForm);
            }
        }
    }
}