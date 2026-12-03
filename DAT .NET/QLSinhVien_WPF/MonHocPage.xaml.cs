using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace QLsinhvien
{
    public partial class MonHocPage : Page
    {
        private DataRowView old;

        public MonHocPage()
        {
            InitializeComponent();
            TaiDuLieu();
        }

        private void TaiDuLieu()
        {
            try
            {
                DanhSach.ItemsSource = KetNoi.Doc("SELECT Mamon, Tenmon, Sotinchi FROM MonHoc").DefaultView;
                LamMoi();
            }
            catch (Exception ex) { BaoLoi(ex); }
        }

        private void LamMoi()
        {
            DanhSach.SelectedItem = null;
            old = null;
            inpMamon.IsReadOnly = false;
            inpMamon.Clear();
            inpTenmon.Clear();
            inpSotinchi.Clear();
        }

        private void LamMoi_Click(object sender, RoutedEventArgs e) { TaiDuLieu(); }

        private void ChonDong(object sender, SelectionChangedEventArgs e)
        {
            DataRowView row = DanhSach.SelectedItem as DataRowView;
            if (row == null) return;

            old = row;
            inpMamon.IsReadOnly = true;
            inpMamon.Text = Convert.ToString(row["Mamon"]);
            inpTenmon.Text = Convert.ToString(row["Tenmon"]);
            inpSotinchi.Text = Convert.ToString(row["Sotinchi"]);
        }

        private void Them_Click(object sender, RoutedEventArgs e) { Luu(false); }
        private void Sua_Click(object sender, RoutedEventArgs e) { Luu(true); }

        private void Luu(bool sua)
        {
            try
            {
                if (sua && old == null) throw new Exception("Vui lòng chọn dòng cần sửa!");
                if (!sua && old != null) throw new Exception("Nhấn Làm mới trước khi thêm!");

                string maMon = inpMamon.Text.Trim();
                string tenMon = inpTenmon.Text.Trim();
                string soTinChi = inpSotinchi.Text.Trim();

                if (maMon == "") throw new Exception("Vui lòng nhập mã môn học!");
                if (tenMon == "") throw new Exception("Vui lòng nhập tên môn học!");
                if (soTinChi == "") throw new Exception("Vui lòng nhập số tín chỉ!");

                int number;
                if (!int.TryParse(soTinChi, out number) || number <= 0)
                    throw new Exception("Số tín chỉ phải là số nguyên dương!");

                int count;
                if (sua)
                {
                    count = KetNoi.Ghi("UPDATE MonHoc SET Tenmon=@Tenmon, Sotinchi=@Sotinchi WHERE Mamon=@oldMamon",
                        "@Tenmon", tenMon, "@Sotinchi", number, "@oldMamon", old["Mamon"]);
                }
                else
                {
                    count = KetNoi.Ghi("INSERT INTO MonHoc (Mamon, Tenmon, Sotinchi) VALUES (@Mamon, @Tenmon, @Sotinchi)",
                        "@Mamon", maMon, "@Tenmon", tenMon, "@Sotinchi", number);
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
                int count = KetNoi.Ghi("DELETE FROM MonHoc WHERE Mamon=@oldMamon", "@oldMamon", old["Mamon"]);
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
