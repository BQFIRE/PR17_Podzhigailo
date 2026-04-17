using System.Windows.Controls;

namespace PR17.Services
{
    public static class NavigationService
    {
        public static Frame MainFrame { get; set; }

        public static void Navigate(Page page)
        {
            MainFrame?.Navigate(page);
        }

        public static void GoBack()
        {
            if (MainFrame != null && MainFrame.CanGoBack)
            {
                MainFrame.GoBack();
            }
        }
    }
}
