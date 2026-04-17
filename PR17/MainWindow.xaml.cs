using System.Windows;
using PR17.Pages;
using PR17.Services;
using NavigationEventArgs = System.Windows.Navigation.NavigationEventArgs;

namespace PR17
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            PR17.Services.NavigationService.MainFrame = MainFrame;
            MainFrame.Navigated += MainFrame_Navigated;
            PR17.Services.NavigationService.Navigate(new StartPage());
            UpdateUserText();
        }

        private void MainFrame_Navigated(object sender, NavigationEventArgs e)
        {
            UpdateUserText();
        }

        private void UpdateUserText()
        {
            CurrentUserText.Text = AppData.CurrentUser == null
                ? "Гость"
                : $"Текущий пользователь: {AppData.CurrentUser.FullName} ({AppData.CurrentUser.Role})";
        }
    }
}
