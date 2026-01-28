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
    /// Логика взаимодействия для EventsManagementPage.xaml
    /// </summary>
    public partial class EventsManagementPage : Page
    {
        private AppUser _user;
        private string _role;
        private System.Collections.ObjectModel.ObservableCollection<Event> _allEvents;

        public EventsManagementPage(AppUser user)
        {
            InitializeComponent();
            _user = user;
            LoadRole();
            LoadEvents();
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

        private void LoadEvents()
        {
            using (var db = new OrganizationConferencesDBEntities())
            {
                _allEvents = new System.Collections.ObjectModel.ObservableCollection<Event>(
                    db.Event.Include("City").ToList()
                );
                lvEvents.ItemsSource = _allEvents;
            }
        }

        private void ApplyFilter()
        {
            string filter = txtSearch.Text?.Trim().ToLower() ?? "";
            var filtered = _allEvents.Where(e =>
                e.Name.ToLower().Contains(filter) ||
                (e.Description != null && e.Description.ToLower().Contains(filter))
            ).ToList();

            lvEvents.ItemsSource = filtered;
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilter();
        }

        private void LvEvents_PreviewMouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            var item = FindVisualParent<ListViewItem>(e.OriginalSource as DependencyObject);
            if (item != null && item.Content is Event ev)
            {
                if (_role == "Organizer")
                {
                    var result = MessageBox.Show(
                        "Вы точно хотите удалить мероприятие?",
                        "Подтверждение",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question
                    );
                    if (result == MessageBoxResult.Yes)
                    {
                        DeleteEvent(ev);
                    }
                }
            }
        }

        private void LvEvents_PreviewMouseRightButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            var item = FindVisualParent<ListViewItem>(e.OriginalSource as DependencyObject);
            if (item != null && item.Content is Event ev)
            {
                if (_role == "Organizer")
                {
                    NavigationService.Navigate(new EventEditPage(ev, _user, this));
                }
            }
        }

        private void DeleteEvent(Event ev)
        {
            using (var db = new OrganizationConferencesDBEntities())
            {
                bool hasActivities = db.Activity.Any(a => a.EventId == ev.EventId);
                if (hasActivities)
                {
                    MessageBox.Show(
                        "Нельзя удалить мероприятие: есть связанные активности.",
                        "Ошибка",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning
                    );
                    return;
                }

                db.Event.Remove(ev);
                db.SaveChanges();

                _allEvents.Remove(ev);
                lvEvents.Items.Refresh();
            }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new EventEditPage(null, _user, this));
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        public void RefreshEvents()
        {
            LoadEvents();
        }

        private static T FindVisualParent<T>(DependencyObject child) where T : DependencyObject
        {
            while (child != null)
            {
                if (child is T parent)
                    return parent;
                child = VisualTreeHelper.GetParent(child);
            }
            return null;
        }
    }
}
