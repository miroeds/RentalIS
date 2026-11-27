using System;
using System.Linq;
using System.Windows;
using RentalIS.Models;

namespace RentalIS
{
    public partial class ChangePasswordWindow : Window
    {
        private string _login;

        public ChangePasswordWindow(string login)
        {
            InitializeComponent();
            _login = login; // Запоминаем логин пользователя, который меняет пароль
        }

        private void BtnChangePassword_Click(object sender, RoutedEventArgs e)
        {
            string oldPass = PbOldPassword.Password.Trim();
            string newPass = PbNewPassword.Password.Trim();
            string confirmPass = PbConfirmPassword.Password.Trim();

            if (string.IsNullOrEmpty(oldPass) || string.IsNullOrEmpty(newPass) || string.IsNullOrEmpty(confirmPass))
            {
                MessageBox.Show("Все поля обязательны для заполнения!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (newPass != confirmPass)
            {
                MessageBox.Show("Новый пароль и подтверждение не совпадают!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (var db = new AppDbContext())
            {
                var user = db.Users.FirstOrDefault(u => u.Login == _login);

                if (user != null && user.PasswordHash == oldPass)
                {
                    user.PasswordHash = newPass;
                    user.MustChangePassword = false; // Сбрасываем флаг
                    db.SaveChanges();

                    MessageBox.Show("Пароль успешно изменен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Текущий пароль введен неверно!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}