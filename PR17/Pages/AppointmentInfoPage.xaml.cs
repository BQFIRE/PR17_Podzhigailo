using System.Windows;
using System.Windows.Controls;
using PR17.Models;
using PR17.Services;

namespace PR17.Pages
{
    public partial class AppointmentInfoPage : Page
    {
        private readonly Appointment _appointment;

        public AppointmentInfoPage(Appointment appointment)
        {
            InitializeComponent();
            _appointment = appointment;
            ShowInfo();
        }

        private void ShowInfo()
        {
            InfoText.Text =
                $"Дата и время: {_appointment.DateTime:dd.MM.yyyy HH:mm}\n" +
                $"Клиент: {_appointment.Client?.FullName}\n" +
                $"Телефон клиента: {_appointment.Client?.Phone}\n" +
                $"Услуга: {_appointment.ServiceType.Name}\n" +
                $"Комментарий: {_appointment.Comment}\n" +
                $"Статус: {_appointment.Status}";
        }

        private void FinishButton_Click(object sender, RoutedEventArgs e)
        {
            _appointment.Status = "Выполнено";
            ShowInfo();
            MessageBox.Show("Запись завершена.");
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
