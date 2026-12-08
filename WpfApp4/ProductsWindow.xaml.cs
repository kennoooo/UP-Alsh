using System.Linq;
using System.Windows;

namespace WpfApp4 // Убедитесь, что совпадает с именем вашего проекта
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
            // Если вошел Гость (Core.CurrentUser == null)
            if (Core.CurrentUser == null)
            {
                UserNameTextBlock.Text = "Гость";
                RoleTitleTextBlock.Text = "Каталог товаров (Гость)";
                OrdersButton.Visibility = Visibility.Collapsed;
                AddProductButton.Visibility = Visibility.Collapsed;
                EditProductButton.Visibility = Visibility.Collapsed;
                return;
            }

            // Если вошел авторизованный пользователь — выводим ФИО в правый верхний угол
            UserNameTextBlock.Text = Core.CurrentUser.User_Name?.Trim();

            switch (Core.CurrentUser.User_role_ID)
            {
                case 1: // Администратор
                    RoleTitleTextBlock.Text = "Панель администратора";
                    OrdersButton.Visibility = Visibility.Visible;
                    AddProductButton.Visibility = Visibility.Visible;
                    EditProductButton.Visibility = Visibility.Visible;
                    break;
                case 2: // Менеджер
                    RoleTitleTextBlock.Text = "Панель менеджера";
                    OrdersButton.Visibility = Visibility.Visible;
                    break;
                case 3: // Авторизированный клиент
                    RoleTitleTextBlock.Text = "Каталог товаров (Клиент)";
                    break;
            }
        }

        private void LoadProducts()
        {
            // Загрузка всех товаров из БД в ListView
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
