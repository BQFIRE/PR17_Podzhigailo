using System;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;
using PR17.Models;

namespace PR17.Windows
{
    public partial class ProductDetailsWindow : Window
    {
        public ProductDetailsWindow(Product product)
        {
            InitializeComponent();

            TitleText.Text = product.Name;
            DescriptionText.Text = product.Description;
            InfoText.Text =
                $"Тип товара: {product.ProductType.Name}\n" +
                $"Производитель: {product.Manufacturer.Name}\n" +
                $"Рейтинг: {product.Rating:F1}\n" +
                $"Цена: {product.Price:N0} руб.\n" +
                $"Скидка: {product.DiscountPercent}%\n" +
                $"Цена со скидкой: {product.FinalPrice:N0} руб.\n" +
                $"Путь к фото: {product.ImagePath}";

            TryLoadImage(product.ImagePath);
        }

        private void TryLoadImage(string path)
        {
            var fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, path ?? string.Empty);
            if (File.Exists(fullPath))
            {
                ProductImage.Source = new BitmapImage(new Uri(fullPath));
                NoImageText.Visibility = Visibility.Collapsed;
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
