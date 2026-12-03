using System;
using System.Data.SqlClient;
using System.Windows;

namespace QLsinhvien
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            Loaded += (sender, e) => txtTaikhoan.Focus();
        }

        private void DangNhap_Click(object sender, RoutedEventArgs e)
        {
            string taiKhoan = txtTaikhoan.Text.Trim();
            string matKhau = txtMatkhau.Password;

            if (taiKhoan == "" || matKhau == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = KetNoi.MoKetNoi())
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM TaiKhoan WHERE Tentaikhoan = @taikhoan AND Matkhau = @matkhau", conn))
                {
                    cmd.Parameters.AddWithValue("@taikhoan", taiKhoan);
                    cmd.Parameters.AddWithValue("@matkhau", matKhau);

                    if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                    {
                        MainWindow main = new MainWindow();
                        Application.Current.MainWindow = main;
                        main.Show();
                        Close();
                    }
                    else
                    {
                        MessageBox.Show("Tên đăng nhập hoặc mật khẩu không chính xác!", "Đăng nhập thất bại", MessageBoxButton.OK, MessageBoxImage.Error);
                        txtMatkhau.Clear();
                        txtMatkhau.Focus();
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    "Không thể kiểm tra tài khoản trong cơ sở dữ liệu.\n" +
                    "Hãy kiểm tra kết nối SQL Server và chạy file TaoBangTaiKhoan.sql.\n\n" +
                    ex.Message,
                    "Lỗi cơ sở dữ liệu",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
        private void TaoTaiKhoan_Click(object sender, RoutedEventArgs e)
        {
            TaoTaiKhoanWindow window = new TaoTaiKhoanWindow();
            window.Owner = this;
            window.ShowDialog();
        }

        private void Thoat_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}
