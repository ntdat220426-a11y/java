using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace QLsinhvien
{
    public partial class SinhVienPage : Page
    {
        private DataRowView old;

        public SinhVienPage()
        {
            InitializeComponent();
            TaiDuLieu();
        }

        private void TaiDuLieu()
        {
            try
            {
                DanhSach.ItemsSource = KetNoi.Doc("SELECT Masv, Hoten, Gioitinh, Ngaysinh, Lop FROM SinhVien").DefaultView;
                LamMoi();
            }
            catch (Exception ex) { BaoLoi(ex); }
        }

        private void LamMoi()
        {
            DanhSach.SelectedItem = null;
            old = null;
            inpMasv.IsReadOnly = false;
            inpMasv.Clear();
            inpHoten.Clear();
            inpGioitinh.SelectedIndex = -1;
            inpNgaysinh.SelectedDate = DateTime.Today;
            inpLop.Clear();
        }

        private void LamMoi_Click(object sender, RoutedEventArgs e) { TaiDuLieu(); }

        private void ChonDong(object sender, SelectionChangedEventArgs e)
        {
            DataRowView row = DanhSach.SelectedItem as DataRowView;
            if (row == null) return;

            old = row;
            inpMasv.IsReadOnly = true;
            inpMasv.Text = Convert.ToString(row["Masv"]);
            inpHoten.Text = Convert.ToString(row["Hoten"]);
            inpGioitinh.SelectedIndex = -1;

            foreach (ComboBoxItem item in inpGioitinh.Items)
            {
                if (Convert.ToString(item.Content) == Convert.ToString(row["Gioitinh"]))
                {
                    inpGioitinh.SelectedItem = item;
                    break;
                }
            }

            inpNgaysinh.SelectedDate = row["Ngaysinh"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["Ngaysinh"]);
            inpLop.Text = Convert.ToString(row["Lop"]);
        }

        private void Them_Click(object sender, RoutedEventArgs e) { Luu(false); }
        private void Sua_Click(object sender, RoutedEventArgs e) { Luu(true); }

        private void Luu(bool sua)
        {
            try
            {
                if (sua && old == null) throw new Exception("Vui lòng chọn dòng cần sửa!");
                if (!sua && old != null) throw new Exception("Nhấn Làm mới trước khi thêm!");

                string maSinhVien = inpMasv.Text.Trim();
                string hoTen = inpHoten.Text.Trim();
                string gioiTinh = (inpGioitinh.SelectedItem as ComboBoxItem)?.Content as string;
                DateTime? ngaySinh = inpNgaysinh.SelectedDate;
                string lop = inpLop.Text.Trim();

                if (maSinhVien == "") throw new Exception("Vui lòng nhập mã sinh viên!");
                if (hoTen == "") throw new Exception("Vui lòng nhập họ và tên!");
                if (string.IsNullOrWhiteSpace(gioiTinh)) throw new Exception("Vui lòng chọn giới tính!");
                if (!ngaySinh.HasValue) throw new Exception("Vui lòng chọn ngày sinh!");
                if (ngaySinh.Value.Date > DateTime.Today) throw new Exception("Ngày sinh không được ở tương lai!");
                if (lop == "") throw new Exception("Vui lòng nhập lớp!");

                int count;
                if (sua)
                {
                    count = KetNoi.Ghi("UPDATE SinhVien SET Hoten=@Hoten, Gioitinh=@Gioitinh, Ngaysinh=@Ngaysinh, Lop=@Lop WHERE Masv=@oldMasv",
                        "@Hoten", hoTen, "@Gioitinh", gioiTinh, "@Ngaysinh", ngaySinh.Value.Date, "@Lop", lop, "@oldMasv", old["Masv"]);
                }
                else
                {
                    count = KetNoi.Ghi("INSERT INTO SinhVien (Masv, Hoten, Gioitinh, Ngaysinh, Lop) VALUES (@Masv, @Hoten, @Gioitinh, @Ngaysinh, @Lop)",
                        "@Masv", maSinhVien, "@Hoten", hoTen, "@Gioitinh", gioiTinh, "@Ngaysinh", ngaySinh.Value.Date, "@Lop", lop);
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
                int count = KetNoi.Ghi("DELETE FROM SinhVien WHERE Masv=@oldMasv", "@oldMasv", old["Masv"]);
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
