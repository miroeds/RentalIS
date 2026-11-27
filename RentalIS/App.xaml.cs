using System.Windows;
using RentalIS.Models;
using System.Linq;

namespace RentalIS
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Создаем базу данных при первом запуске
            using (var db = new AppDbContext())
            {
                db.Database.EnsureCreated();

                // Если пользователей нет, добавляем Администратора по умолчанию
                if (!db.Users.Any())
                {
                    db.Users.Add(new User
                    {
                        Login = "admin",
                        PasswordHash = "admin", // Пока пароль простым текстом
                        Role = "Администратор",
                        MustChangePassword = true
                    });
                    db.SaveChanges();
                }
            }
        }
    }
}