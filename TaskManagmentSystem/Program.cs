using System;
using System.Windows.Forms;
using TaskManagmentSystem.Models;

namespace TaskManagmentSystem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            using (var loginForm = new LoginForm())
            {
                if (loginForm.ShowDialog() == DialogResult.OK && loginForm.LoggedInUser != null)
                {
                    User loggedInUser = loginForm.LoggedInUser;
                    Application.Run(new Form1(loggedInUser));
                }
            }
        
    }
    }
}
