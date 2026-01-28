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
    /// Логика взаимодействия для EventDailPage.xaml
    /// </summary>
    public partial class EventDailPage : Page
    {
        public EventDailPage(int eventId)
        {
            InitializeComponent();
            LoadEvent(eventId);
        }

        private void LoadEvent(int eventId)
        {
            using (var db = new OrganizationConferencesDBEntities()) {
                var ev = db.Event
                    .Include("City.Country")
                    .Include("AppUser")
                    .FirstOrDefault(e => e.EventId == eventId);
                if (ev != null) {

                    this.DataContext = ev;
                    txtName.Text = ev.Name;
                    txtDate.Text = $"Дата: {ev.StartDate:d}";
                    txtCity.Text = $"город: {ev.City?.Name}, {ev.City?.Country?.NameRu}";
                    txtOrganizer.Text = $"Организатор: {ev.AppUser?.FirstName} {ev.AppUser?.Patronymic}";
                    txtDescription.Text = ev.Description ?? "Описание отсутствует";

                   
                
                }
            
            }
        }
    }
}
