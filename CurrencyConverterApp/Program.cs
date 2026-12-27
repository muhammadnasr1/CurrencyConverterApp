using System;
using System.Windows.Forms;
using CurrencyConverterApp.Forms;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            while (true)
            {
                using (LoginForm login = new LoginForm())
                {
                    if (login.ShowDialog() != DialogResult.OK)
                        break;
                }

                AppState.StartSession();
                MainForm main = new MainForm();
                Application.Run(main);

                if (!main.LoggedOut) break;
                AppState.EndSession();
            }
        }
    }
}
