using System.Windows;
using System.Windows.Controls;
using PR17.Models;
using PR17.Services;

namespace PR17.Pages
{
    public partial class AppointmentDetailsPage : Page
    {
        private readonly Appointment _appointment;

        public AppointmentDetailsPage(Appointment appointment)
        {
            InitializeComponent();
            _appointment = appointment;
            PaymentComboBox.SelectedIndex = 0;
            AppointmentInfoText.Text =
                $"Услуга: {_appointment.ServiceType.Name}\n" +
                $"Мастер: {_appointment.Master.FullName}\n" +
                $"Дата и время: {_appointment.DateTime:dd.MM.yyyy HH:mm}\n" +
                $"Цена: {_appointment.ServiceType.Price:N0} руб.";
        }

        private void BookButton_Click(object sender, RoutedEventArgs e)
        {
            if (AppData.CurrentUser == null || AppData.CurrentUser.Role != RoleType.Client)
            {
                MessageBox.Show("Записаться может только авторизованный клиент.");
                return;
            }

            var result = MessageBox.Show("Подтвердить запись на выбранную услугу?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes)
            {
                return;
            }

            var paymentItem = PaymentComboBox.SelectedItem as ComboBoxItem;
            _appointment.Client = AppData.CurrentUser;
            _appointment.PaymentMethod = paymentItem?.Content?.ToString();
            _appointment.Comment = CommentTextBox.Text;
            _appointment.Status = "Записан";

            MessageBox.Show("Запись успешно создана.");
            NavigationService.Navigate(new ClientAccountPage());
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
