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
    /// Логика взаимодействия для MainPage.xaml
    /// </summary>
    public partial class MainPage : Page
    {
        private System.Collections.ObjectModel.ObservableCollection<Event> _allEvents;

        public MainPage()
        {
            InitializeComponent();
            LoadEvents();
        }

        private void LoadEvents()
        {
            using (var db = new OrganizationConferencesDBEntities())
            {
                _allEvents = new System.Collections.ObjectModel.ObservableCollection<Event>(
                    db.Event.ToList()
                );

                var directions = _allEvents
                    .Where(e => !string.IsNullOrEmpty(e.Description))
                    .Select(e => e.Description)
                    .Distinct()
                    .OrderBy(d => d)
                    .ToList();

                cmbDirectionFilter.Items.Clear();
                cmbDirectionFilter.Items.Add(new ComboBoxItem { Content = "Все направления", Tag = "" });
                foreach (var dir in directions)
                {
                    cmbDirectionFilter.Items.Add(new ComboBoxItem { Content = dir, Tag = dir });
                }
                cmbDirectionFilter.SelectedIndex = 0;

                ApplyFilter();
            }
        }

        private void ApplyFilter()
        {
            var filtered = _allEvents.AsEnumerable();

            if (cmbDirectionFilter.SelectedItem is ComboBoxItem dirItem && dirItem.Tag is string direction)
            {
                if (!string.IsNullOrEmpty(direction))
                {
                    filtered = filtered.Where(e => e.Description == direction);
                }
            }

            if (dpDateFilter.SelectedDate.HasValue)
            {
                DateTime selectedDate = dpDateFilter.SelectedDate.Value.Date;
                filtered = filtered.Where(e => e.StartDate.Date == selectedDate);
            }

            lvEvents.ItemsSource = filtered.ToList();
        }

        private void OnFilterChanged(object sender, RoutedEventArgs e)
        {
            ApplyFilter();
        }

        private void LvEvents_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lvEvents.SelectedItem is Event ev)
            {
                NavigationService.Navigate(new EventDailPage(ev.EventId));
                lvEvents.SelectedItem = null;
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new LoginPage());
        }
    }
}
