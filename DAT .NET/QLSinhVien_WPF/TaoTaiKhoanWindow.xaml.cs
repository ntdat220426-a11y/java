using System;
using System.Data.SqlClient;
using System.Windows;

namespace QLsinhvien
{
    public partial class TaoTaiKhoanWindow : Window
    {
        public TaoTaiKhoanWindow()
        {
            InitializeComponent();
        }

        private void TaoTaiKhoan_Click(object sender, RoutedEventArgs e)
        {
            string tenTaiKhoan = txtTaikhoan.Text.Trim();
            string matKhau = txtMatkhau.Password;

            if (tenTaiKhoan == "" || matKhau == "" || txtNhapLai.Password == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (tenTaiKhoan.Length < 4 || matKhau.Length < 6)
            {
                MessageBox.Show("Tên đăng nhập cần ít nhất 4 ký tự và mật khẩu ít nhất 6 ký tự!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (matKhau != txtNhapLai.Password)
            {
                MessageBox.Show("Mật khẩu nhập lại không khớp!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = KetNoi.MoKetNoi())
                using (SqlCommand cmd = new SqlCommand("INSERT INTO TaiKhoan (Tentaikhoan, Matkhau) VALUES (@ten, @matkhau)", conn))
                {
                    cmd.Parameters.AddWithValue("@ten", tenTaiKhoan);
                    cmd.Parameters.AddWithValue("@matkhau", matKhau);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Tạo tài khoản thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                Close();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    MessageBox.Show("Tên đăng nhập đã được sử dụng!",
                        "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                else
                {
                    MessageBox.Show(
                        "Không thể tạo tài khoản. Hãy kiểm tra cơ sở dữ liệu.\n" + ex.Message,
                        "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }

        private void QuayLai_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
