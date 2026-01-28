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

namespace OrganizationConferencesApp.Pages
{
    /// <summary>
    /// Логика взаимодействия для LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txtIdNumber.Text) || string.IsNullOrEmpty(txtPassword.Password))
            {
                MessageBox.Show("Введите IdNumber и пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (var db = new OrganizationConferencesDBEntities())
                {
                    var user = db.AppUser
                        .Include("Role")
                        .FirstOrDefault(u => u.IdNumber == txtIdNumber.Text && u.Password == txtPassword.Password);

                    if (user == null)
                    {
                        MessageBox.Show("Пользователь с такими данными не найден!", "Ошибка авторизации", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    else
                    {
                        string role = user.Role?.FirstOrDefault()?.Name ?? "";

                        Page nextPage = null;
                        switch (role)
                        {
                            case "Organizer":
                                nextPage = new OrganizerPage(user);
                                break;
                            case "Participant":
                                nextPage = new OrganizerPage(user);
                                break;
                            case "Jury":
                                nextPage = new OrganizerPage(user);
                                break;
                            case "Moderator":
                                nextPage = new OrganizerPage(user);
                                break;
                            default:
                                nextPage = new MainPage();
                                break;
                        }

                        NavigationService.Navigate(nextPage);
                    }
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Ошибка базы данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnGuest_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new MainPage());
        }
    }
}
