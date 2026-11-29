using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Linq;


namespace PasswordManager
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        int lenght = 8;
        string specialCharacter = "!@#$%^&*()-_=+[]{}\\|;:'\",.<>/?`~";
        string letter = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";
        string digit = "0123456789";
        Random random = new Random();
        string password;
        string charasters;
        int indexCharasters;
        bool isOpen;
        public MainWindow()
        {
            InitializeComponent();

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            btn_copy.Content = "Копировать";
            if (spec_box.IsChecked == true && digit_box.IsChecked == true)
            {
                password = "";
                for (int i = 0; i < lenght; i++)
                {
                    charasters = letter + specialCharacter + digit;
                    indexCharasters = random.Next(0, charasters.Length);
                    password += charasters[indexCharasters];
                }

            }
            else if (spec_box.IsChecked == true)
            {
                
                password = "";
                for (int i = 0; i < lenght; i++)
                {
                    charasters = letter + specialCharacter;
                    indexCharasters = random.Next(0, charasters.Length);
                    password += charasters[indexCharasters];
                }
            }
            else if (digit_box.IsChecked == true)
            {
                password = "";
                for (int i = 0; i < lenght; i++)
                {
                    charasters = letter + digit;
                    indexCharasters = random.Next(0, charasters.Length);
                    password += charasters[indexCharasters];
                }
            }
            else
            {
                password = "";
                for (int i = 0; i < lenght; i++)
                {
                    int indexLetter = random.Next(0, letter.Length);
                    password += letter[indexLetter];
                }
            }
            password_txt.Text = password;
            
        }

        public void Button_Click_1(object sender, RoutedEventArgs e)
        {
            password_txt.Text = "";
            lenght += 1;
            if (lenght >= 30)
            {
                lenght = 8;
                MessageBox.Show("Некорректная длина");
                lb_lenght.Content = $"Длина: {lenght}";
            }
            else
            {
                lb_lenght.Content = $"Длина: {lenght}";
            }
        }

        public void Button_Click_2(object sender, RoutedEventArgs e)
        {
            password_txt.Text = "";
            lenght -= 1;
            if (lenght <= 8)
            {
                lenght = 8;
                MessageBox.Show("Некорректная длина");
                lb_lenght.Content = $"Длина: {lenght}";
            }
            else
            {
                lb_lenght.Content = $"Длина: {lenght}";
            }
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            Clipboard.SetText(password_txt.Text);
            btn_copy.Content = "Пароль скопирован";
        }

        public void MenuItem_Click(object sender, RoutedEventArgs e)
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

        public void MenuItem_Click_1(object sender, RoutedEventArgs e)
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
    }
}