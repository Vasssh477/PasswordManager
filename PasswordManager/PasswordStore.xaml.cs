using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Collections.ObjectModel;

namespace PasswordManager
{

    /// <summary>
    /// Логика взаимодействия для PasswordStore.xaml
    /// </summary>
    public partial class PasswordStore : Window
    {
        ObservableCollection<Password> passwords = new ObservableCollection<Password>();

        public PasswordStore()
        {
            InitializeComponent();
            password_datagrid.ItemsSource = passwords;

            passwords.Add(new Password
            {
                ServiceName = "GitHub",
                ServiceAdress = "https://github.com",
                Login = "developer",
                Passwords = "Test123!",
                CreatedAt = DateTime.Now
            });

        }

    }
}
