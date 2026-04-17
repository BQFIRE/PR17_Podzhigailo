using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.VisualBasic;
using PR17.Models;
using PR17.Services;

namespace PR17.Pages
{
    public partial class AdminPage : Page
    {
        public AdminPage()
        {
            InitializeComponent();

            if (AppData.CurrentUser == null || AppData.CurrentUser.Role != RoleType.Administrator)
            {
                MessageBox.Show("Страница доступна только администратору.");
                NavigationService.Navigate(new StartPage());
                return;
            }

            RefreshUsers();
        }

        private void RefreshUsers()
        {
            UsersGrid.ItemsSource = AppData.Users.ToList();
        }

        private void AddUserButton_Click(object sender, RoutedEventArgs e)
        {
            var fullName = Interaction.InputBox("Введите ФИО пользователя", "Новый пользователь", "Новый Пользователь");
            if (string.IsNullOrWhiteSpace(fullName))
            {
                return;
            }

            AppData.Users.Add(new User
            {
                Id = AppData.GetNextId(AppData.Users),
                FullName = fullName,
                Phone = "+7 900 000-00-00",
                Role = RoleType.Client
            });
            RefreshUsers();
        }

        private void ChangeRoleButton_Click(object sender, RoutedEventArgs e)
        {
            var user = UsersGrid.SelectedItem as User;
            if (user == null)
            {
                MessageBox.Show("Выберите пользователя.");
                return;
            }

            var roles = Enum.GetValues(typeof(RoleType)).Cast<RoleType>().ToList();
            var nextRoleIndex = (roles.IndexOf(user.Role) + 1) % roles.Count;
            user.Role = roles[nextRoleIndex];
            RefreshUsers();
        }

        private void FreezeUserButton_Click(object sender, RoutedEventArgs e)
        {
            var user = UsersGrid.SelectedItem as User;
            if (user == null)
            {
                MessageBox.Show("Выберите пользователя.");
                return;
            }

            user.IsFrozen = !user.IsFrozen;
            RefreshUsers();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
