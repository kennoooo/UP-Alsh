using System.Linq;
using System.Windows;

namespace WpfApp4
{
    public partial class ProductsWindow : Window
    {
        public ProductsWindow()
        {
            InitializeComponent();
            ConfigureUserInterface();
            LoadProducts();
        }

        private void ConfigureUserInterface()
        {
            if (Core.CurrentUser == null)
            {
                UserNameTextBlock.Text = "Гость";
                RoleTitleTextBlock.Text = "Каталог товаров (Гость)";
                OrdersButton.Visibility = Visibility.Collapsed;
                AddProductButton.Visibility = Visibility.Collapsed;
                EditProductButton.Visibility = Visibility.Collapsed;
                return;
            }

            UserNameTextBlock.Text = Core.CurrentUser.User_Name?.Trim();

            switch (Core.CurrentUser.User_role_ID)
            {
                case 1:
                    RoleTitleTextBlock.Text = "Панель администратора";
                    OrdersButton.Visibility = Visibility.Visible;
                    AddProductButton.Visibility = Visibility.Visible;
                    EditProductButton.Visibility = Visibility.Visible;
                    break;
                case 2: 
                    RoleTitleTextBlock.Text = "Панель менеджера";
                    OrdersButton.Visibility = Visibility.Visible;
                    break;
                case 3: 
                    RoleTitleTextBlock.Text = "Каталог товаров (Клиент)";
                    break;
            }
        }

        private void LoadProducts()
        {
            ProductsListView.ItemsSource = Core.DB.Product_.ToList();
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            Core.CurrentUser = null;
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }
    }
}
