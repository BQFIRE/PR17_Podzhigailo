using System.Linq;
using System.Windows;
using System.Windows.Controls;
using PR17.Models;
using PR17.Services;

namespace PR17.Pages
{
    public partial class StartPage : Page
    {
        public StartPage()
        {
            InitializeComponent();
            LoadData();
            UpdateRoleButtons();
        }

        private void LoadData()
        {
            ServiceComboBox.ItemsSource = AppData.Services.ToList();
            MasterComboBox.ItemsSource = AppData.Users.Where(user => user.Role == RoleType.Master && !user.IsFrozen).ToList();
            MastersItemsControl.ItemsSource = AppData.Users.Where(user => user.Role == RoleType.Master && !user.IsFrozen).ToList();
            ServiceComboBox.SelectedIndex = 0;
            RefreshSlots();
        }

        private void UpdateRoleButtons()
        {
            var user = AppData.CurrentUser;
            AccountButton.Visibility = user != null && user.Role == RoleType.Client ? Visibility.Visible : Visibility.Collapsed;
            MasterButton.Visibility = user != null && user.Role == RoleType.Master ? Visibility.Visible : Visibility.Collapsed;
            ManagerButton.Visibility = user != null && user.Role == RoleType.Manager ? Visibility.Visible : Visibility.Collapsed;
            AdminButton.Visibility = user != null && user.Role == RoleType.Administrator ? Visibility.Visible : Visibility.Collapsed;
            LogoutButton.Visibility = user != null ? Visibility.Visible : Visibility.Collapsed;
        }

        private void RefreshSlots()
        {
            var service = ServiceComboBox.SelectedItem as ServiceType;
            var master = MasterComboBox.SelectedItem as User;

            SlotsListBox.ItemsSource = AppData.Appointments
                .Where(appointment => !appointment.IsBooked && appointment.Status == "Свободно")
                .Where(appointment => service == null || appointment.ServiceType == service)
                .Where(appointment => master == null || appointment.Master == master)
                .OrderBy(appointment => appointment.DateTime)
                .Select(appointment => $"{appointment.DateTime:dd.MM.yyyy HH:mm} | {appointment.Master.FullName} | {appointment.ServiceType.Name} | {appointment.ServiceType.Price:N0} руб.")
                .ToList();
        }

        private void Filters_Changed(object sender, SelectionChangedEventArgs e)
        {
            RefreshSlots();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new LoginPage());
        }

        private void ProductsButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ProductsPage());
        }

        private void AppointmentsButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AppointmentSlotsPage(ServiceComboBox.SelectedItem as ServiceType, MasterComboBox.SelectedItem as User));
        }

        private void AccountButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ClientAccountPage());
        }

        private void MasterButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new MasterPage());
        }

        private void ManagerButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ManagerPage());
        }

        private void AdminButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AdminPage());
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            AppData.CurrentUser = null;
            MessageBox.Show("Вы вышли из аккаунта.");
            NavigationService.Navigate(new StartPage());
        }
    }
}
