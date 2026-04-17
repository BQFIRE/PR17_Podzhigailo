using System.Linq;
using System.Windows;
using System.Windows.Controls;
using PR17.Models;
using PR17.Services;

namespace PR17.Pages
{
    public partial class MasterPage : Page
    {
        private User CurrentMaster
        {
            get { return AppData.CurrentUser; }
        }

        public MasterPage()
        {
            InitializeComponent();

            if (AppData.CurrentUser == null || AppData.CurrentUser.Role != RoleType.Master)
            {
                MessageBox.Show("Страница доступна только мастеру.");
                NavigationService.Navigate(new StartPage());
                return;
            }

            BuildServiceCheckboxes();
            RefreshAppointments();
        }

        private void BuildServiceCheckboxes()
        {
            ServicesPanel.Children.Clear();
            foreach (var service in AppData.Services)
            {
                var checkBox = new CheckBox
                {
                    Content = service.Name,
                    Margin = new Thickness(8),
                    IsChecked = CurrentMaster.MasterServices.Contains(service),
                    Tag = service
                };
                checkBox.Checked += ServiceCheckBox_Changed;
                checkBox.Unchecked += ServiceCheckBox_Changed;
                ServicesPanel.Children.Add(checkBox);
            }
        }

        private void ServiceCheckBox_Changed(object sender, RoutedEventArgs e)
        {
            var checkBox = sender as CheckBox;
            var service = checkBox?.Tag as ServiceType;
            if (service == null)
            {
                return;
            }

            if (checkBox.IsChecked == true && !CurrentMaster.MasterServices.Contains(service))
            {
                CurrentMaster.MasterServices.Add(service);
            }
            else if (checkBox.IsChecked == false && CurrentMaster.MasterServices.Contains(service))
            {
                CurrentMaster.MasterServices.Remove(service);
            }
        }

        private void RefreshAppointments()
        {
            AppointmentsGrid.ItemsSource = AppData.Appointments
                .Where(item => item.Master == CurrentMaster && item.Client != null)
                .OrderBy(item => item.DateTime)
                .ToList();
        }

        private void OpenButton_Click(object sender, RoutedEventArgs e)
        {
            var appointment = (sender as FrameworkElement)?.DataContext as Appointment;
            if (appointment != null)
            {
                NavigationService.Navigate(new AppointmentInfoPage(appointment));
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
