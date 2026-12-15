using System;
using System.Collections.Generic;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using static shoes.MessedgeHelper;
using static shoes.Services.Function;
namespace shoes.Pages
{
    /// <summary>
    /// Логика взаимодействия для AuthPage.xaml
    /// </summary>
    public partial class AuthPage : Page
    {
        MainWindow MainWindow = Application.Current.MainWindow as MainWindow;
        public AuthPage()
        {
            InitializeComponent();
            //MessageBox.Show($"{BestProduct().Id}");
        }
        /// <summary>
        /// Вход в приложение
        /// </summary>
        /// <param name="login"></param>
        /// <param name="password"></param>
        /// <returns>Результат операции в булево</returns>
        private bool Enter(string login, string password)
        {
            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                ShowWarning("Введите логин или пароль");
                return false;
            }
            var user = Core.FootwearEntities.User.AsNoTracking().FirstOrDefault(u => u.Login == login && u.Password == password);
            if (user == null)
            {
                ShowWarning("Пользователь с такими данными не найден!");
                return false;
            }
            else
            {
                Core.AuthUsers = user;
                return true;
            }
        }

        private void EnterBtn_Click(object sender, RoutedEventArgs e)
        {
            if (Enter(loginText.Text, passwordText.Password))
            {
                MainWindow.showMenu();
            }
        }
    }
}
