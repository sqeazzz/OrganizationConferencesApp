using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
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
using Path = System.IO.Path;

namespace OrganizationConferencesApp.Pages
{
    /// <summary>
    /// Логика взаимодействия для EventEditPage.xaml
    /// </summary>
    public partial class EventEditPage : Page
    {
        private Event _event;
        private AppUser _user;
        private EventsManagementPage _parentPage;
        private string _selectedImagePath;
        public EventEditPage(Event ev, AppUser user, EventsManagementPage parentPage)
        {
            InitializeComponent();
            _event = ev;
            _user = user;
            _parentPage = parentPage;
            LoadCities();
            if (_event != null)
            {
                LoadEvent();
                Title = "Редактирование мероприятия";
            }
            else
            {
                Title = "Создание мероприятия";
            }
        }

        private void LoadCities()
        {
            using (var db = new OrganizationConferencesDBEntities())
            {
                cmbCity.ItemsSource = db.City.ToList();
            }
        }

     

        private void LoadEvent()
        {
            txtName.Text = _event.Name;
            txtDescription.Text = _event.Description ?? "";

            foreach (ComboBoxItem item in cmbDirection.Items)
            {
                if (item.Content.ToString() == _event.Description)
                {
                    cmbDirection.SelectedItem = item;
                    break;
                }
            }

            if (_event.City != null)
                cmbCity.SelectedValue = _event.CityId;

         

            dpStartDate.SelectedDate = _event.StartDate;
            dpEndDate.SelectedDate = _event.StartDate.AddDays(_event.Days - 1);

            if (!string.IsNullOrEmpty(_event.LogoFile))
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", _event.LogoFile);
                if (File.Exists(path))
                {
                    imgLogo.Source = new System.Windows.Media.Imaging.BitmapImage(new System.Uri(path));
                }
            }

        }

        private void BtnSelectImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog
            {
                Filter = "Image files (*.png;*.jpg)|*.png;*.jpg"
            };
            if (dlg.ShowDialog() == true)
            {
                _selectedImagePath = dlg.FileName;
                imgLogo.Source = new System.Windows.Media.Imaging.BitmapImage(new System.Uri(_selectedImagePath));
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название мероприятия.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cmbDirection.SelectedItem == null)
            {
                MessageBox.Show("Выберите направление.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cmbCity.SelectedItem == null)
            {
                MessageBox.Show("Выберите город.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

           

            if (!dpStartDate.SelectedDate.HasValue || !dpEndDate.SelectedDate.HasValue)
            {
                MessageBox.Show("Укажите дату начала и окончания.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DateTime start = dpStartDate.SelectedDate.Value;
            DateTime end = dpEndDate.SelectedDate.Value;

            if (end < start)
            {
                MessageBox.Show("Дата окончания не может быть раньше даты начала.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int days = (end - start).Days + 1;

            using (var db = new OrganizationConferencesDBEntities())
            {
                if (_event == null)
                {
                    _event = new Event();
                    db.Event.Add(_event);
                }

                _event.Name = txtName.Text;
                _event.Description = (cmbDirection.SelectedItem as ComboBoxItem)?.Content.ToString();
                _event.CityId = ((City)cmbCity.SelectedItem).CityId;
                _event.StartDate = start;
                _event.Days = days;
                

                if (!string.IsNullOrEmpty(_selectedImagePath))
                {
                    string fileName = Path.GetFileName(_selectedImagePath);
                    string dest = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", fileName);
                    Directory.CreateDirectory(Path.GetDirectoryName(dest));
                    File.Copy(_selectedImagePath, dest, overwrite: true);
                    _event.LogoFile = fileName;
                }

                db.SaveChanges();

                if (_event.EventId > 0 && _event.Days > 0)
                {
                    CreateActivitySchedule(db, _event);
                }

                MessageBox.Show("Мероприятие сохранено.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                _parentPage.RefreshEvents();
                NavigationService.GoBack();
            }
        }
        private void CreateActivitySchedule(OrganizationConferencesDBEntities db, Event ev)
        {
            for (int day = 1; day <= ev.Days; day++)
            {
                bool exists = db.Activity.Any(a => a.EventId == ev.EventId && a.DayNumber == day);
                if (!exists)
                {
                    db.Activity.Add(new Activity
                    {
                        EventId = ev.EventId,
                        Name = $"Активность дня {day}",
                        DayNumber = day,
                        StartTime = new TimeSpan(10, 0, 0),
                        DurationMinutes = 90
                    });
                }
            }
            db.SaveChanges();
        }

        private void BtnAddActivity_Click(object sender, RoutedEventArgs e)
        {
            if (_event == null || _event.EventId <= 0)
            {
                MessageBox.Show("Сначала сохраните мероприятие.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            NavigationService.Navigate(new ActivityEditPage(null, _user, null, _event));
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (_event == null || _event.EventId <= 0) return;

            using (var db = new OrganizationConferencesDBEntities())
            {
                bool hasActivities = db.Activity.Any(a => a.EventId == _event.EventId);
                if (hasActivities)
                {
                    MessageBox.Show("Нельзя удалить мероприятие: есть активности.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var result = MessageBox.Show("Вы точно хотите удалить мероприятие?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    db.Event.Remove(_event);
                    db.SaveChanges();
                    MessageBox.Show("Мероприятие удалено.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    _parentPage.RefreshEvents();
                    NavigationService.GoBack();
                }
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

    }
}
