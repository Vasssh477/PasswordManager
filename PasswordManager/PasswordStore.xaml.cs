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
using System.Linq;

namespace PasswordManager
{

    /// <summary>
    /// Логика взаимодействия для PasswordStore.xaml
    /// </summary>
    public partial class PasswordStore : Window
    {
        bool isOpen;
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

        private void MenuItem_Click1(object sender, RoutedEventArgs e)
        {
            isOpen = Application.Current.Windows.OfType<MainWindow>().Any();
            if (!isOpen)
            {
                MenuNavigation.OpenGeneration();
            }
            else
            {
                return;
            }
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            isOpen = Application.Current.Windows.OfType<PasswordStore>().Any();
            if (!isOpen)
            {
                MenuNavigation.OpenStore();
            }
            else
            {
                return;
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            AddingForm addingForm = new AddingForm();
            addingForm.Show();
        }
    }
}
