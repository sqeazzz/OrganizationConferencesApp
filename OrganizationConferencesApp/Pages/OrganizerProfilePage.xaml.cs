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
    /// Логика взаимодействия для OrganizerProfilePage.xaml
    /// </summary>
    public partial class OrganizerProfilePage : Page
    {
        private AppUser _user;
        public OrganizerProfilePage(AppUser user)
        {
            InitializeComponent();
            _user = user;
            LoadUserData();
        }

        private void LoadUserData()
        {
            txtIdNumber.Text = _user.IdNumber;
            txtFirstName.Text = _user.FirstName;
            txtPatronymic.Text = _user.Patronymic ?? "";
            txtEmail.Text = _user.Email ?? "";
            txtPhone.Text = _user.Phone ?? "";
        }

        private void chkShowPassword_Checked(object sender, RoutedEventArgs e)
        {
            tbNewPassword.Text = txtNewPassword.Password;
            tbConfirmPassword.Text = txtConfirmPassword.Password;

            txtNewPassword.Visibility = Visibility.Collapsed;
            txtConfirmPassword.Visibility = Visibility.Collapsed;
            tbNewPassword.Visibility = Visibility.Visible;
            tbConfirmPassword.Visibility = Visibility.Visible;

        }


        private void chkShowPassword_Unchecked(object sender, RoutedEventArgs e)
        {
            txtNewPassword.Password = tbNewPassword.Text;
            txtConfirmPassword.Password = tbConfirmPassword.Text;

            txtNewPassword.Visibility = Visibility.Visible;
            txtConfirmPassword.Visibility = Visibility.Visible;
            tbNewPassword.Visibility = Visibility.Collapsed;
            tbConfirmPassword.Visibility = Visibility.Collapsed;

        }


       

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            string newPwd, confirmPwd;

            if(chkShowPassword.IsChecked == true)
            {
                newPwd = tbNewPassword.Text;
                confirmPwd = tbConfirmPassword.Text;
            }
            else
            {
                newPwd = txtNewPassword.Password;
                confirmPwd = txtConfirmPassword.Password;
            }

            if (!string.IsNullOrEmpty(newPwd) && newPwd != confirmPwd)
            {
                MessageBox.Show("Пароли не совпадают", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (var db = new OrganizationConferencesDBEntities())
            {
                var user = db.AppUser.First(u => u.UserId == _user.UserId);
                user.FirstName = txtFirstName.Text;
                user.Patronymic = string.IsNullOrWhiteSpace(txtPatronymic.Text) ? null : txtPatronymic.Text;
                user.Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text;
                user.Phone = string.IsNullOrWhiteSpace(txtPhone.Text) ? null : txtPhone.Text;

                if (!string.IsNullOrEmpty(newPwd)) user.Password = newPwd;

                db.SaveChanges();
                _user = user;

                MessageBox.Show("Данные успешно сохранены", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();

        }
    }
}
