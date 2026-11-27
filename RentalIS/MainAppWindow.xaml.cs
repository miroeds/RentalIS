using System;
using System.Linq;
using System.Windows;
using RentalIS.Models;

namespace RentalIS
{
    public partial class MainAppWindow : Window
    {
        public MainAppWindow()
        {
            InitializeComponent();
            LoadData();
        }

        // Загрузка данных при открытии окна
        private void LoadData()
        {
            using (var db = new AppDbContext())
            {
                DgProducts.ItemsSource = db.Products.ToList();
                DgClients.ItemsSource = db.Clients.ToList();
                DgUsers.ItemsSource = db.Users.ToList();
            }
        }

        // Кнопка "Добавить товар"
        private void BtnAddProduct_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TbProductName.Text) || string.IsNullOrWhiteSpace(TbProductPrice.Text))
            {
                MessageBox.Show("Заполните название и цену товара!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (var db = new AppDbContext())
            {
                db.Products.Add(new Product
                {
                    Name = TbProductName.Text,
                    PricePerDay = decimal.Parse(TbProductPrice.Text),
                    Status = "Свободен",
                    CategoryId = 1 // Временно ставим категорию 1
                });
                db.SaveChanges();
            }
            TbProductName.Clear();
            TbProductPrice.Clear();
            LoadData(); // Обновляем таблицу
        }

        // Кнопка "Добавить клиента"
        private void BtnAddClient_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TbClientName.Text))
            {
                MessageBox.Show("Введите ФИО клиента!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (var db = new AppDbContext())
            {
                db.Clients.Add(new Client
                {
                    FullName = TbClientName.Text,
                    Phone = TbClientPhone.Text
                });
                db.SaveChanges();
            }
            TbClientName.Clear();
            TbClientPhone.Clear();
            LoadData();
        }

        // Кнопка "Добавить пользователя"
        private void BtnAddUser_Click(object sender, RoutedEventArgs e)
        {
            string login = TbNewUserLogin.Text.Trim();
            string password = TbNewUserPassword.Text.Trim();

            // Получаем выбранную роль
            string role = "Сотрудник";
            if (CbNewUserRole.SelectedItem is System.Windows.Controls.ComboBoxItem item)
            {
                role = item.Content.ToString();
            }

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Заполните логин и пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (var db = new AppDbContext())
            {
                // Проверка, что такой логин не занят
                if (db.Users.Any(u => u.Login == login))
                {
                    MessageBox.Show("Пользователь с таким логином уже существует!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                db.Users.Add(new User
                {
                    Login = login,
                    PasswordHash = password,
                    Role = role,
                    MustChangePassword = true // Важно! Новый пользователь обязан сменить пароль
                });
                db.SaveChanges();
            }

            TbNewUserLogin.Clear();
            TbNewUserPassword.Clear();
            LoadData();
            MessageBox.Show("Пользователь успешно добавлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}