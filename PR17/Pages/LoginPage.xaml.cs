using System.Linq;
using System.Windows;
using System.Windows.Controls;
using PR17.Models;
using PR17.Services;

namespace PR17.Pages
{
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
            UserComboBox.ItemsSource = AppData.Users.Where(user => !user.IsFrozen).ToList();
            UserComboBox.SelectionChanged += UserComboBox_SelectionChanged;
            UserComboBox.SelectedIndex = 0;
        }

        private void UserComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var user = UserComboBox.SelectedItem as User;
            RoleTextBlock.Text = user?.Role.ToString() ?? string.Empty;
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            var user = UserComboBox.SelectedItem as User;
            if (user == null)
            {
                MessageBox.Show("Выберите пользователя.");
                return;
            }

            AppData.CurrentUser = user;
            MessageBox.Show($"Вы вошли как {user.FullName} ({user.Role}).");
            NavigationService.Navigate(new StartPage());
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
