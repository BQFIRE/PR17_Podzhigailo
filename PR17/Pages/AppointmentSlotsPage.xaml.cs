using System.Linq;
using System.Windows;
using System.Windows.Controls;
using PR17.Models;
using PR17.Services;

namespace PR17.Pages
{
    public partial class AppointmentSlotsPage : Page
    {
        private readonly ServiceType _service;
        private readonly User _master;

        public AppointmentSlotsPage(ServiceType service, User master)
        {
            InitializeComponent();
            _service = service;
            _master = master;
            HeaderText.Text = "Доступные записи";
            DateFilterPicker.SelectedDate = System.DateTime.Today;
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            var selectedDate = DateFilterPicker.SelectedDate;
            AppointmentsGrid.ItemsSource = AppData.Appointments
                .Where(appointment => appointment.Status == "Свободно" && !appointment.IsBooked)
                .Where(appointment => _service == null || appointment.ServiceType == _service)
                .Where(appointment => _master == null || appointment.Master == _master)
                .Where(appointment => !selectedDate.HasValue || appointment.DateTime.Date == selectedDate.Value.Date)
                .OrderBy(appointment => appointment.DateTime)
                .ToList();
        }

        private void DateFilterPicker_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            RefreshGrid();
        }

        private void ChooseButton_Click(object sender, RoutedEventArgs e)
        {
            var appointment = (sender as FrameworkElement)?.DataContext as Appointment;
            if (appointment != null)
            {
                NavigationService.Navigate(new AppointmentDetailsPage(appointment));
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
