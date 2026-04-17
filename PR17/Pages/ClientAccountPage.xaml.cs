using System.Linq;
using System.Windows;
using System.Windows.Controls;
using PR17.Models;
using PR17.Services;

namespace PR17.Pages
{
    public partial class ClientAccountPage : Page
    {
        public ClientAccountPage()
        {
            InitializeComponent();

            if (AppData.CurrentUser == null || AppData.CurrentUser.Role != RoleType.Client)
            {
                MessageBox.Show("Страница доступна только клиенту.");
                NavigationService.Navigate(new StartPage());
                return;
            }

            AppointmentsGrid.ItemsSource = AppData.Appointments.Where(item => item.Client == AppData.CurrentUser).OrderByDescending(item => item.DateTime).ToList();
            OrdersGrid.ItemsSource = AppData.Orders.Where(item => item.Client == AppData.CurrentUser).OrderByDescending(item => item.Id).ToList();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
