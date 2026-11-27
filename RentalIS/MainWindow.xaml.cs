using System;
using System.Linq;
using System.Windows;
using RentalIS.Models;

namespace RentalIS
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = TbLogin.Text.Trim();
            string password = PbPassword.Password.Trim();

            // Проверка на пустые поля
            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (var db = new AppDbContext())
            {
                var user = db.Users.FirstOrDefault(u => u.Login == login);

                // 1. Если пользователя нет
                if (user == null)
                {
                    MessageBox.Show("Вы ввели неверный логин или пароль. Пожалуйста проверьте ещё раз введенные данные", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // 2. Если аккаунт заблокирован
                if (user.IsBlocked)
                {
                    MessageBox.Show("Вы заблокированы. Обратитесь к администратору", "Блокировка", MessageBoxButton.OK, MessageBoxImage.Stop);
                    return;
                }

                // 3. Проверка пароля
                if (user.PasswordHash != password)
                {
                    user.FailedAttempts++;

                    // Если 3 попытки - блокируем
                    if (user.FailedAttempts >= 3)
                    {
                        user.IsBlocked = true;
                        db.SaveChanges();
                        MessageBox.Show("Вы заблокированы. Обратитесь к администратору", "Блокировка", MessageBoxButton.OK, MessageBoxImage.Stop);
                        return;
                    }

                    db.SaveChanges();
                    MessageBox.Show($"Вы ввели неверный логин или пароль. Пожалуйста проверьте ещё раз введенные данные.\nОсталось попыток: {3 - user.FailedAttempts}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Успешный вход
                user.FailedAttempts = 0;
                user.LastLoginDate = DateTime.Now;
                db.SaveChanges();

                // Проверка на смену пароля при первом входе
                if (user.MustChangePassword)
                {
                    MessageBox.Show("Вы успешно авторизовались! Вам необходимо сменить пароль.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                    ChangePasswordWindow changeWin = new ChangePasswordWindow(user.Login);
                    changeWin.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Вы успешно авторизовались!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                // ОТКРЫВАЕМ ГЛАВНОЕ ОКНО
                MainAppWindow mainWin = new MainAppWindow();
                mainWin.Show();
                this.Close(); // Закрываем окно авторизации
            }
        }
    }
}