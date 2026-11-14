
using Electronic_Journal.Data;

namespace Electronic_Journal
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                if (AuthenticationService.AdminExists())
                {
                    Application.Run(new LoginForm());
                }
                else
                {
                    Application.Run(new AdminSetupForm());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не вдалося підключитися до бази даних.\n\n" + ex.Message,
                    "Помилка запуску",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
