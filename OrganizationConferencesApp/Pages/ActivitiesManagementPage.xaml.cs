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
    /// Логика взаимодействия для ActivitiesManagementPage.xaml
    /// </summary>
    public partial class ActivitiesManagementPage : Page
    {
        private AppUser _user;
        private string _role;
        private System.Collections.ObjectModel.ObservableCollection<Activity> _allActivities;

        public ActivitiesManagementPage(AppUser user)
        {
            InitializeComponent();
            _user = user;
            LoadRole();
            LoadActivities();
        }

        private void LoadRole()
        {
            using (var db = new OrganizationConferencesDBEntities())
            {
                var userWithRole = db.AppUser
                    .Include("Role")
                    .FirstOrDefault(u => u.UserId == _user.UserId);

                _role = userWithRole?.Role?.FirstOrDefault()?.Name?.Trim() ?? "Гость";
            }

            if (_role != "Organizer")
            {
                btnAdd.Visibility = Visibility.Collapsed;
            }
        }

        private void LoadActivities()
        {
            using (var db = new OrganizationConferencesDBEntities())
            {
                var activities = db.Activity
                    .Include("Event")
                    .Include("AppUser")
                    .Include("AppUser1")
                    .Include("AppUser2")
                    .Include("AppUser3")
                    .ToList();

                _allActivities = new System.Collections.ObjectModel.ObservableCollection<Activity>(activities);
                lvActivities.ItemsSource = _allActivities;

                var events = db.Event.Select(e => new { e.EventId, e.Name }).ToList();
                cmbEventFilter.Items.Clear();
                cmbEventFilter.Items.Add(new ComboBoxItem { Content = "Все мероприятия", Tag = -1 });
                foreach (var ev in events)
                {
                    cmbEventFilter.Items.Add(new ComboBoxItem { Content = ev.Name, Tag = ev.EventId });
                }
                cmbEventFilter.SelectedIndex = 0;

                cmbSortOrder.SelectedIndex = 0;
            }
        }

        private void ApplyFilter()
        {
            var filtered = _allActivities.AsEnumerable();

            string search = txtSearch.Text?.Trim().ToLower() ?? "";
            if (!string.IsNullOrEmpty(search))
            {
                filtered = filtered.Where(a => a.Name.ToLower().Contains(search));
            }

            if (cmbEventFilter.SelectedItem is ComboBoxItem selectedItem && selectedItem.Tag is int eventId)
            {
                if (eventId != -1)
                {
                    filtered = filtered.Where(a => a.EventId == eventId);
                }
            }

            bool isAscending = true;
            if (cmbSortOrder.SelectedItem is ComboBoxItem sortItem && sortItem.Tag is string order)
            {
                isAscending = order == "asc";
            }

            if (isAscending)
                filtered = filtered.OrderBy(a => a.StartTime);
            else
                filtered = filtered.OrderByDescending(a => a.StartTime);

            lvActivities.ItemsSource = filtered.ToList();
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilter();
        }

        private void cmbEventFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilter();
        }

        private void cmbSortOrder_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilter();
        }

        private void LvActivities_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lvActivities.SelectedItem is Activity activity)
            {
                if (_role == "Organizer")
                {
                    NavigationService.Navigate(new ActivityEditPage(activity, _user, this));
                }
                lvActivities.SelectedItem = null;
            }
        }

        private void LvActivities_MouseRightButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (lvActivities.SelectedItem is Activity activity)
            {
                if (_role == "Organizer")
                {
                    var result = MessageBox.Show("Вы точно хотите удалить активность?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
                    if (result == MessageBoxResult.Yes)
                    {
                        DeleteActivity(activity);
                    }
                }
            }
        }

        private void DeleteActivity(Activity activity)
        {
            using (var db = new OrganizationConferencesDBEntities())
            {
                var act = db.Activity
                    .Include("AppUser")
                    .Include("AppUser1")
                    .Include("AppUser2")
                    .Include("AppUser3")
                    .FirstOrDefault(a => a.ActivityId == activity.ActivityId);

                if (act == null) return;

                bool hasRelatedUsers =
                    act.AppUser != null ||
                    act.AppUser1 != null ||
                    act.AppUser2 != null ||
                    act.AppUser3 != null;

                if (hasRelatedUsers)
                {
                    MessageBox.Show("Нельзя удалить активность: есть связанные участники или члены жюри.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                db.Activity.Remove(act);
                db.SaveChanges();

                _allActivities.Remove(activity);
                ApplyFilter();
            }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ActivityEditPage(null, _user, this));
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        public void RefreshActivities()
        {
            LoadActivities();
        }
    }
}
