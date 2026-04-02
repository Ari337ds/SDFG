using SDFG.Entities;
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

namespace SDFG.Pages
{
    /// <summary>
    /// Логика взаимодействия для AuthorizationPage.xaml
    /// </summary>
    public partial class AuthorizationPage : Page
    {
        public AuthorizationPage()
        {
            InitializeComponent();
        }
        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            var currentuser = App.Context.Users
                .FirstOrDefault(p => p.Login == TBoxLogin.Text && p.Password == PboxPassword.Password);

            if (currentuser != null)
            {
                // Сохраняем текущего пользователя
                App.CurrentUser = currentuser;

                // НАПРАВЛЯЕМ НА ProductPage
                NavigationService.Navigate(new Pages.ProductPage());
            }
            else
            {
                // Если пользователь не найден, выводим ошибку
                MessageBox.Show("Неверный логин или пароль.");
            }
        }
        //вход для гостя
        private void BtnGuest_Click(object sender, RoutedEventArgs e)
        {
            // Здесь создается специальный экземпляр пользователя-гостя,
            // или можно оставить CurrentUser пустой
            App.CurrentUser = new Users() { FIO = "Гость" };
            NavigationService.Navigate(new Pages.ProductPage());
            MessageBox.Show("Вы вошли как гость!");
        }
    }
}