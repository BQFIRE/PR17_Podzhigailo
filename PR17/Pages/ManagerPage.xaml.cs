using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.VisualBasic;
using PR17.Models;
using PR17.Services;

namespace PR17.Pages
{
    public partial class ManagerPage : Page
    {
        public ManagerPage()
        {
            InitializeComponent();

            if (AppData.CurrentUser == null || AppData.CurrentUser.Role != RoleType.Manager)
            {
                MessageBox.Show("Страница доступна только менеджеру.");
                NavigationService.Navigate(new StartPage());
                return;
            }

            RefreshAll();
        }

        private void RefreshAll()
        {
            AppointmentsGrid.ItemsSource = AppData.Appointments.OrderBy(item => item.DateTime).ToList();
            OrdersGrid.ItemsSource = AppData.Orders.OrderByDescending(item => item.Id).ToList();
            ProductsGrid.ItemsSource = AppData.Products.ToList();
            ManufacturersGrid.ItemsSource = AppData.Manufacturers.ToList();
            ProductTypesGrid.ItemsSource = AppData.ProductTypes.ToList();
            ServicesGrid.ItemsSource = AppData.Services.ToList();
        }

        private void CreateAppointmentButton_Click(object sender, RoutedEventArgs e)
        {
            var client = AppData.Users.FirstOrDefault(user => user.Role == RoleType.Client);
            var master = AppData.Users.FirstOrDefault(user => user.Role == RoleType.Master);
            var service = AppData.Services.FirstOrDefault();
            if (client == null || master == null || service == null)
            {
                return;
            }

            AppData.Appointments.Add(new Appointment
            {
                Id = AppData.GetNextId(AppData.Appointments),
                Client = client,
                Master = master,
                ServiceType = service,
                DateTime = DateTime.Today.AddDays(3).AddHours(13),
                PaymentMethod = "Карта",
                Status = "Записан",
                Comment = "Создано менеджером"
            });
            RefreshAll();
        }

        private void CancelAppointmentButton_Click(object sender, RoutedEventArgs e)
        {
            var appointment = AppointmentsGrid.SelectedItem as Appointment;
            if (appointment == null)
            {
                MessageBox.Show("Выберите запись.");
                return;
            }

            appointment.Status = "Отменено";
            RefreshAll();
        }

        private void MoveAppointmentButton_Click(object sender, RoutedEventArgs e)
        {
            var appointment = AppointmentsGrid.SelectedItem as Appointment;
            if (appointment == null)
            {
                MessageBox.Show("Выберите запись.");
                return;
            }

            appointment.DateTime = appointment.DateTime.AddDays(1);
            RefreshAll();
        }

        private void CloseOrderButton_Click(object sender, RoutedEventArgs e)
        {
            var order = OrdersGrid.SelectedItem as Order;
            if (order == null)
            {
                MessageBox.Show("Выберите заказ.");
                return;
            }

            order.Status = "Выдан";
            RefreshAll();
        }

        private void AddProductButton_Click(object sender, RoutedEventArgs e)
        {
            var name = Interaction.InputBox("Введите название товара", "Новый товар", "Новый товар");
            if (string.IsNullOrWhiteSpace(name))
            {
                return;
            }

            AppData.Products.Add(new Product
            {
                Id = AppData.GetNextId(AppData.Products),
                Name = name,
                Description = "Описание можно изменить в коде",
                DiscountPercent = 0,
                Manufacturer = AppData.Manufacturers.First(),
                ProductType = AppData.ProductTypes.First(),
                Price = 1000,
                Rating = 4.0,
                ImagePath = "Images/Products/new-product.jpg"
            });
            RefreshAll();
        }

        private void AddDiscountButton_Click(object sender, RoutedEventArgs e)
        {
            var product = ProductsGrid.SelectedItem as Product;
            if (product == null)
            {
                MessageBox.Show("Выберите товар.");
                return;
            }

            product.DiscountPercent = Math.Min(product.DiscountPercent + 5, 90);
            RefreshAll();
        }

        private void FreezeProductButton_Click(object sender, RoutedEventArgs e)
        {
            var product = ProductsGrid.SelectedItem as Product;
            if (product == null)
            {
                MessageBox.Show("Выберите товар.");
                return;
            }

            product.IsFrozen = !product.IsFrozen;
            RefreshAll();
        }

        private void AddManufacturerButton_Click(object sender, RoutedEventArgs e)
        {
            var name = Interaction.InputBox("Введите название производителя", "Производитель", "Новый производитель");
            if (string.IsNullOrWhiteSpace(name))
            {
                return;
            }

            AppData.Manufacturers.Add(new Manufacturer { Id = AppData.GetNextId(AppData.Manufacturers), Name = name });
            RefreshAll();
        }

        private void AddProductTypeButton_Click(object sender, RoutedEventArgs e)
        {
            var name = Interaction.InputBox("Введите тип товара", "Тип товара", "Новый тип");
            if (string.IsNullOrWhiteSpace(name))
            {
                return;
            }

            AppData.ProductTypes.Add(new ProductType { Id = AppData.GetNextId(AppData.ProductTypes), Name = name });
            RefreshAll();
        }

        private void AddServiceButton_Click(object sender, RoutedEventArgs e)
        {
            var name = Interaction.InputBox("Введите название услуги", "Услуга", "Новая услуга");
            if (string.IsNullOrWhiteSpace(name))
            {
                return;
            }

            AppData.Services.Add(new ServiceType
            {
                Id = AppData.GetNextId(AppData.Services),
                Name = name,
                Price = 1000,
                Description = "Описание услуги"
            });
            RefreshAll();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
