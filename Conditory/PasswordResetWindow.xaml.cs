using System.Windows;
using System.Windows.Input;

namespace Conditory
{
    public partial class PasswordResetWindow : Window
    {
        public PasswordResetWindow()
        {
            InitializeComponent();
        }

        private void NextButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(EmailBox.Text))
            {
                MessageBox.Show("Введите вашу почту", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Переход к следующему окну (код которого мы скоро посмотрим)
            VerificationCodeWindow verificationWindow = new VerificationCodeWindow();
            verificationWindow.Show();
            this.Close();
        }

        private void BackButton_Click(object sender, MouseButtonEventArgs e)
        {
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }
    }
}