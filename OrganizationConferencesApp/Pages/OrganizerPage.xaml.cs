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
    /// Логика взаимодействия для OrganizerPage.xaml
    /// </summary>
    public partial class OrganizerPage : Page
    {
        private AppUser _user;
        private string _role;

        public OrganizerPage(AppUser user)
        {
            InitializeComponent();
            _user = user;
            LoadUserData();
        }

        private void LoadUserData()
        {
            using (var db = new OrganizationConferencesDBEntities())
            {
                var userWithRole = db.AppUser
                    .Include("Role")
                    .FirstOrDefault(u => u.UserId == _user.UserId);

                _role = userWithRole?.Role?.FirstOrDefault()?.Name?.Trim() ?? "Гость";
            }

            string time;
            int hour = System.DateTime.Now.Hour;
            if (hour < 12) time = "Доброе утро";
            else if (hour < 18) time = "Добрый день";
            else time = "Добрый вечер";

            lblGreeting.Text = $"{time}, {_user.FirstName} {_user.Patronymic}! ({_role})";

            btnEvents.Visibility = Visibility.Collapsed;
            btnActivity.Visibility = Visibility.Collapsed;

            switch (_role)
            {
                case "Organizer":
                case "Moderator":
                    btnEvents.Visibility = Visibility.Visible;
                    btnActivity.Visibility = Visibility.Visible;
                    break;

                case "Jury":
                    btnActivity.Visibility = Visibility.Visible;
                    break;

            }

            this.DataContext = _user;
        }

        private void btnProf_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new OrganizerProfilePage(_user));
        }

        private void btnEvents_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new EventsManagementPage(_user));
        }

        private void btnActivity_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ActivitiesManagementPage(_user));
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new LoginPage());
        }
    }
}
