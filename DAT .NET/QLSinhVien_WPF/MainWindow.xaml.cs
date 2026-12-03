using System.Windows;

namespace QLsinhvien
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            NoiDung.Navigate(new SinhVienPage());
        }

        private void SinhVienPage_Click(object sender, RoutedEventArgs e) { NoiDung.Navigate(new SinhVienPage()); }
        private void HocKyPage_Click(object sender, RoutedEventArgs e) { NoiDung.Navigate(new HocKyPage()); }
        private void MonHocPage_Click(object sender, RoutedEventArgs e) { NoiDung.Navigate(new MonHocPage()); }
        private void DangKyPage_Click(object sender, RoutedEventArgs e) { NoiDung.Navigate(new DangKyPage()); }

        private void DangXuat_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                LoginWindow login = new LoginWindow();
                Application.Current.MainWindow = login;
                login.Show();
                Close();
            }
        }
    }
}
