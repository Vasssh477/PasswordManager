using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace PasswordManager
{
    public static class MenuNavigation
    {
        public static void OpenGeneration()
        {
            MainWindow main = new MainWindow();
            main.Show();
        }
        public static void OpenStore()
        {
            PasswordStore passwordStore = new PasswordStore();
            passwordStore.Show();
        }
    }
}
