using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace QLsinhvien
{
    public partial class HocKyPage : Page
    {
        private DataRowView old;

        public HocKyPage()
        {
            InitializeComponent();
            TaiDuLieu();
        }

        private void TaiDuLieu()
        {
            try
            {
                DanhSach.ItemsSource = KetNoi.Doc("SELECT Mahocky, Tenhocky, Namhoc FROM HocKy").DefaultView;
                LamMoi();
            }
            catch (Exception ex) { BaoLoi(ex); }
        }

        private void LamMoi()
        {
            DanhSach.SelectedItem = null;
            old = null;
            inpMahocky.IsReadOnly = false;
            inpMahocky.Clear();
            inpTenhocky.Clear();
            inpNamhoc.Clear();
        }

        private void LamMoi_Click(object sender, RoutedEventArgs e) { TaiDuLieu(); }

        private void ChonDong(object sender, SelectionChangedEventArgs e)
        {
            DataRowView row = DanhSach.SelectedItem as DataRowView;
            if (row == null) return;

            old = row;
            inpMahocky.IsReadOnly = true;
            inpMahocky.Text = Convert.ToString(row["Mahocky"]);
            inpTenhocky.Text = Convert.ToString(row["Tenhocky"]);
            inpNamhoc.Text = Convert.ToString(row["Namhoc"]);
        }

        private void Them_Click(object sender, RoutedEventArgs e) { Luu(false); }
        private void Sua_Click(object sender, RoutedEventArgs e) { Luu(true); }

        private void Luu(bool sua)
        {
            try
            {
                if (sua && old == null) throw new Exception("Vui lòng chọn dòng cần sửa!");
                if (!sua && old != null) throw new Exception("Nhấn Làm mới trước khi thêm!");

                string maHocKy = inpMahocky.Text.Trim();
                string tenHocKy = inpTenhocky.Text.Trim();
                string namHoc = inpNamhoc.Text.Trim();

                if (maHocKy == "") throw new Exception("Vui lòng nhập mã học kỳ!");
                if (tenHocKy == "") throw new Exception("Vui lòng nhập tên học kỳ!");
                if (namHoc == "") throw new Exception("Vui lòng nhập năm học!");

                int count;
                if (sua)
                {
                    count = KetNoi.Ghi("UPDATE HocKy SET Tenhocky=@Tenhocky, Namhoc=@Namhoc WHERE Mahocky=@oldMahocky",
                        "@Tenhocky", tenHocKy, "@Namhoc", namHoc, "@oldMahocky", old["Mahocky"]);
                }
                else
                {
                    count = KetNoi.Ghi("INSERT INTO HocKy (Mahocky, Tenhocky, Namhoc) VALUES (@Mahocky, @Tenhocky, @Namhoc)",
                        "@Mahocky", maHocKy, "@Tenhocky", tenHocKy, "@Namhoc", namHoc);
                }

                MessageBox.Show(count > 0 ? "Lưu thành công!" : "Không tìm thấy dữ liệu!");
                TaiDuLieu();
            }
            catch (Exception ex) { BaoLoi(ex); }
        }

        private void Xoa_Click(object sender, RoutedEventArgs e)
        {
            if (old == null)
            {
                MessageBox.Show("Vui lòng chọn dòng cần xóa!");
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;

            try
            {
                int count = KetNoi.Ghi("DELETE FROM HocKy WHERE Mahocky=@oldMahocky", "@oldMahocky", old["Mahocky"]);
                MessageBox.Show(count > 0 ? "Xóa thành công!" : "Không tìm thấy dữ liệu!");
                TaiDuLieu();
            }
            catch (Exception ex) { BaoLoi(ex); }
        }

        private void BaoLoi(Exception ex)
        {
            SqlException sql = ex as SqlException;
            string message = sql != null && (sql.Number == 2627 || sql.Number == 2601) ? "Dữ liệu đã tồn tại!" :
                sql != null && sql.Number == 547 ? "Dữ liệu có liên kết hoặc vi phạm ràng buộc!" : ex.Message;
            MessageBox.Show(message, "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
