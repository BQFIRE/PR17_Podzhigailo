using System.Linq;
using System.Windows;
using System.Windows.Controls;
using PR17.Models;
using PR17.Services;
using PR17.Windows;

namespace PR17.Pages
{
    public partial class CartPage : Page
    {
        public CartPage()
        {
            InitializeComponent();

            if (AppData.CurrentUser == null)
            {
                MessageBox.Show("Корзина доступна только после авторизации.");
                NavigationService.Navigate(new LoginPage());
                return;
            }

            RefreshCart();
        }

        private void RefreshCart()
        {
            CartItemsControl.ItemsSource = null;
            CartItemsControl.ItemsSource = AppData.Cart.ToList();
            SummaryText.Text = $"Итого: {AppData.Cart.Sum(item => item.Total):N0} руб.";
        }

        private void IncreaseButton_Click(object sender, RoutedEventArgs e)
        {
            var item = (sender as FrameworkElement)?.DataContext as OrderItem;
            if (item == null)
            {
                return;
            }

            item.Quantity++;
            RefreshCart();
        }

        private void DecreaseButton_Click(object sender, RoutedEventArgs e)
        {
            var item = (sender as FrameworkElement)?.DataContext as OrderItem;
            if (item == null)
            {
                return;
            }

            if (item.Quantity > 1)
            {
                item.Quantity--;
            }

            RefreshCart();
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var item = (sender as FrameworkElement)?.DataContext as OrderItem;
            if (item == null)
            {
                return;
            }

            AppData.Cart.Remove(item);
            RefreshCart();
        }

        private void OrderButton_Click(object sender, RoutedEventArgs e)
        {
            if (AppData.Cart.Count == 0)
            {
                MessageBox.Show("Корзина пуста.");
                return;
            }

            var window = new OrderWindow { Owner = Window.GetWindow(this) };
            if (window.ShowDialog() == true)
            {
                AppData.Orders.Add(window.CreatedOrder);
                AppData.Cart.Clear();
                MessageBox.Show("Заказ оформлен.");
                NavigationService.Navigate(new ClientAccountPage());
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
