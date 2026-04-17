using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using PR17.Models;
using PR17.Services;

namespace PR17.Windows
{
    public partial class OrderWindow : Window
    {
        public Order CreatedOrder { get; private set; }

        public OrderWindow()
        {
            InitializeComponent();
            DeliveryDatePicker.SelectedDate = DateTime.Today.AddDays(1);
            DeliveryDatePicker.DisplayDateStart = DateTime.Today;
            DeliveryDatePicker.DisplayDateEnd = DateTime.Today.AddDays(7);
            PaymentComboBox.SelectedIndex = 0;
            SummaryText.Text = $"Позиций в корзине: {AppData.Cart.Count}\nСумма: {AppData.Cart.Sum(item => item.Total):N0} руб.";
        }

        private void SubmitButton_Click(object sender, RoutedEventArgs e)
        {
            if (DeliveryDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Выберите дату получения заказа.");
                return;
            }

            var paymentItem = PaymentComboBox.SelectedItem as ComboBoxItem;
            CreatedOrder = new Order
            {
                Id = AppData.GetNextId(AppData.Orders),
                Client = AppData.CurrentUser,
                DeliveryDate = DeliveryDatePicker.SelectedDate.Value,
                PaymentMethod = paymentItem?.Content?.ToString(),
                Status = "Новый"
            };

            foreach (var item in AppData.Cart)
            {
                CreatedOrder.Items.Add(new OrderItem { Product = item.Product, Quantity = item.Quantity });
            }

            DialogResult = true;
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
