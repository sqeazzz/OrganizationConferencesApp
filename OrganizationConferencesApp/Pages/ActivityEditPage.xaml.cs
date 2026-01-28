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
    /// Логика взаимодействия для ActivityEditPage.xaml
    /// </summary>
    public partial class ActivityEditPage : Page
    {
        private Activity _activity;
        private AppUser _user;
        private ActivitiesManagementPage _parentpage;
        private Event _preselectedEvent;
        public ActivityEditPage(Activity activity, AppUser user, ActivitiesManagementPage parentpage, Event preselectedEvent = null)
        {
            InitializeComponent();
            _activity = activity;
            _user = user;
            _parentpage = parentpage;
            _preselectedEvent = preselectedEvent;
            LoadEvents();
            if (_activity != null) {
                LoadActivity();
            }
            else if (_preselectedEvent != null)
            {
                cmbEvent.SelectedValue = _preselectedEvent.EventId;
                cmbEvent.IsEnabled = false; 
            }
        }

        private void LoadEvents()
        {
            using (var db = new OrganizationConferencesDBEntities())
            {
                cmbEvent.ItemsSource = db.Event.ToList();
            }
        }

        private void LoadActivity() { 
            txtName.Text = _activity.Name;
            txtDayNumber.Text = _activity.DayNumber.ToString();
            txtDurationMinutes.Text = _activity.DurationMinutes.ToString();
            txtStartTime.Text = _activity.StartTime.ToString(@"hh\:mm");

            if (_activity.Event != null) { 
                cmbEvent.SelectedValue = _activity.EventId;
            }

            
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название активности", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!int.TryParse(txtDayNumber.Text, out int dayNumber) || dayNumber <= 0) {
                MessageBox.Show("Введите корректный номер дня", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!int.TryParse(txtDurationMinutes.Text, out int duration) || duration <= 0)
            {
                MessageBox.Show("Введите корректную длительность в минутах", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if(!TimeSpan.TryParseExact(txtStartTime.Text, @"hh\:mm", null, out TimeSpan startTime))
            {
                MessageBox.Show("Введите время в формате ЧЧ:ММ", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (cmbEvent.SelectedItem != null) {
                MessageBox.Show("Выберите мероприятие", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (var db = new OrganizationConferencesDBEntities()) { 
                if(_activity == null)
                {
                    _activity = new Activity();
                    db.Activity.Add(_activity);
                }

                _activity.Name = txtName.Text;
                _activity.DayNumber = dayNumber;
                _activity.DurationMinutes = duration;
                _activity.StartTime = startTime;
                _activity.EventId = ((Event)cmbEvent.SelectedItem).EventId;

                db.SaveChanges();
                MessageBox.Show("Активность сохранена.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                _parentpage.RefreshActivities();
                NavigationService.GoBack();
            }


        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if (_activity == null || _activity.ActivityId <= 0)
            {
                MessageBox.Show("Невозможно удалить несуществующую активность.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (var db = new OrganizationConferencesDBEntities())
            {
                var act = db.Activity
                    .Include("AppUser")
                    .Include("AppUser1")
                    .Include("AppUser2")
                    .Include("AppUser3")
                    .FirstOrDefault(a => a.ActivityId == _activity.ActivityId);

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

                var result = MessageBox.Show("Вы точно хотите удалить активность?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    db.Activity.Remove(act);
                    db.SaveChanges();
                    MessageBox.Show("Активность удалена.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    _parentpage.RefreshActivities();
                    NavigationService.GoBack();
                }
            }
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
