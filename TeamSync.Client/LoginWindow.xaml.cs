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
using TeamSync.Shared.Models;
using TeamSync.Shared.Services;

namespace TeamSync.Client
{
    public partial class LoginWindow : Window
    {
        private AuthService _authService;

        public LoginWindow()
        {
            InitializeComponent();
            _authService = new AuthService();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string username = LoginUsernameBox.Text;
            string password = LoginPasswordBox.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                StatusMessage.Text = "Заполните все поля!";
                return;
            }

            try
            {
                var user = _authService.Login(username, password);

                if (user != null)
                {
                    var mainWindow = new MainWindow(user);
                    mainWindow.Show();
                    this.Close();
                }
                else
                {
                    StatusMessage.Text = "Неверное имя пользователя или пароль!";
                }
            }
            catch (Exception ex)
            {
                StatusMessage.Text = $"Ошибка: {ex.Message}";
            }
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            string username = RegUsernameBox.Text;
            string nickname = RegNicknameBox.Text;
            string password = RegPasswordBox.Password;
            string confirm = RegConfirmBox.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(nickname) ||
                string.IsNullOrEmpty(password))
            {
                StatusMessage.Text = "Заполните все поля!";
                return;
            }

            if (password != confirm)
            {
                StatusMessage.Text = "Пароли не совпадают!";
                return;
            }

            if (password.Length < 3)
            {
                StatusMessage.Text = "Пароль должен быть не менее 3 символов!";
                return;
            }

            try
            {
                bool success = _authService.Register(username, password, nickname);

                if (success)
                {
                    StatusMessage.Text = "Регистрация успешна! Теперь войдите.";
                    RegUsernameBox.Clear();
                    RegNicknameBox.Clear();
                    RegPasswordBox.Clear();
                    RegConfirmBox.Clear();
                }
                else
                {
                    StatusMessage.Text = "Пользователь с таким именем уже существует!";
                }
            }
            catch (Exception ex)
            {
                StatusMessage.Text = $"Ошибка: {ex.Message}";
            }
        }
    }
}