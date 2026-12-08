using System.Linq;
using System.Windows;

namespace WpfApp4 // Убедитесь, что совпадает с именем вашего проекта
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string userLogin = LoginTextBox.Text.Trim();
            string userPassword = PasswordBox.Password.Trim();

            if (string.IsNullOrEmpty(userLogin) || string.IsNullOrEmpty(userPassword))
            {
                MessageBox.Show("Введите логин и пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var user = Core.DB.Users_.FirstOrDefault(u => u.Login == userLogin && u.Password == userPassword);

            if (user == null)
            {
                MessageBox.Show("Неверный логин или пароль!", "Ошибка авторизации", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            Core.CurrentUser = user;

            string roleName = user.Role_ != null ? user.Role_.Role_name : "Пользователь";
            string fullName = user.User_Name?.Trim();

            MessageBox.Show(
                $"Добро пожаловать, {fullName}!\nВы вошли с ролью: {roleName}.",
                "Успешная авторизация",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            OpenProductsWindow();
        }

        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            Core.CurrentUser = null;

            MessageBox.Show(
                "Вы вошли в систему как Гость.",
                "Вход выполнен",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            OpenProductsWindow();
        }

        private void OpenProductsWindow()
        {
            ProductsWindow productsWindow = new ProductsWindow();
            productsWindow.Show();
            this.Close();
        }
    }
}
