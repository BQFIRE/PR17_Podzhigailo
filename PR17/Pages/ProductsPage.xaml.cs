using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using PR17.Models;
using PR17.Services;
using PR17.Windows;

namespace PR17.Pages
{
    public partial class ProductsPage : Page
    {
        public ProductsPage()
        {
            InitializeComponent();
            TypeComboBox.Items.Add("Все");
            foreach (var type in AppData.ProductTypes)
            {
                TypeComboBox.Items.Add(type);
            }

            ManufacturerComboBox.Items.Add("Все");
            foreach (var manufacturer in AppData.Manufacturers)
            {
                ManufacturerComboBox.Items.Add(manufacturer);
            }

            TypeComboBox.SelectedIndex = 0;
            ManufacturerComboBox.SelectedIndex = 0;
            SortComboBox.SelectedIndex = 0;
            RefreshProducts();
        }

        private void RefreshProducts()
        {
            var products = AppData.Products.Where(product => !product.IsFrozen);

            if (!string.IsNullOrWhiteSpace(SearchTextBox.Text))
            {
                products = products.Where(product => product.Name.ToLower().Contains(SearchTextBox.Text.ToLower()));
            }

            var selectedType = TypeComboBox.SelectedItem as ProductType;
            if (selectedType != null)
            {
                products = products.Where(product => product.ProductType == selectedType);
            }

            var selectedManufacturer = ManufacturerComboBox.SelectedItem as Manufacturer;
            if (selectedManufacturer != null)
            {
                products = products.Where(product => product.Manufacturer == selectedManufacturer);
            }

            var descending = (SortComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString() == "По убыванию";
            ProductsItemsControl.ItemsSource = descending
                ? products.OrderByDescending(product => product.Rating).ToList()
                : products.OrderBy(product => product.Rating).ToList();
        }

        private void ProductCard_Loaded(object sender, RoutedEventArgs e)
        {
            var border = sender as Border;
            var product = border?.DataContext as Product;
            if (border == null || product == null)
            {
                return;
            }

            border.Background = product.DiscountPercent > 15
                ? new SolidColorBrush(Color.FromRgb(255, 241, 210))
                : Brushes.White;
        }

        private void FilterChanged(object sender, RoutedEventArgs e)
        {
            RefreshProducts();
        }

        private void DetailsButton_Click(object sender, RoutedEventArgs e)
        {
            var product = (sender as FrameworkElement)?.DataContext as Product;
            if (product == null)
            {
                return;
            }

            var window = new ProductDetailsWindow(product) { Owner = Window.GetWindow(this) };
            window.ShowDialog();
        }

        private void AddToCartButton_Click(object sender, RoutedEventArgs e)
        {
            if (AppData.CurrentUser == null)
            {
                MessageBox.Show("Для добавления в корзину нужно войти в аккаунт.");
                return;
            }

            var product = (sender as FrameworkElement)?.DataContext as Product;
            if (product == null)
            {
                return;
            }

            var item = AppData.Cart.FirstOrDefault(cartItem => cartItem.Product == product);
            if (item == null)
            {
                AppData.Cart.Add(new OrderItem { Product = product, Quantity = 1 });
            }
            else
            {
                item.Quantity++;
            }

            MessageBox.Show("Товар добавлен в корзину.");
        }

        private void CartButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new CartPage());
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
