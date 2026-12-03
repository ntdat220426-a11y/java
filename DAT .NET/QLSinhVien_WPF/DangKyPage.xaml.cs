using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace QLsinhvien
{
    public partial class DangKyPage : Page
    {
        private DataRowView old;
        private DataTable bangHocKy;

        public DangKyPage()
        {
            InitializeComponent();
            TaiDuLieu();
        }

        private void TaiDuLieu()
        {
            try
            {
                inpMasv.ItemsSource = KetNoi.Doc("SELECT Masv, Hoten FROM SinhVien").DefaultView;
                inpMamon.ItemsSource = KetNoi.Doc("SELECT Mamon, Tenmon FROM MonHoc").DefaultView;
                bangHocKy = KetNoi.Doc("SELECT Mahocky, Tenhocky, Namhoc FROM HocKy ORDER BY Namhoc, Mahocky");
                inpNamhoc.ItemsSource = bangHocKy.DefaultView.ToTable(true, "Namhoc").DefaultView;
                inpNamhoc.DisplayMemberPath = "Namhoc";
                DanhSach.ItemsSource = KetNoi.Doc("SELECT dk.Masv, sv.Hoten, dk.Mahocky, hk.Tenhocky, hk.Namhoc, dk.Mamon, mh.Tenmon, dk.Ngaydangky FROM DangKyMonHoc dk INNER JOIN SinhVien sv ON dk.Masv=sv.Masv INNER JOIN HocKy hk ON dk.Mahocky=hk.Mahocky INNER JOIN MonHoc mh ON dk.Mamon=mh.Mamon").DefaultView;
                LamMoi();
            }
            catch (Exception ex)
            {
                BaoLoi(ex);
            }
        }

        private void ChonNamHoc(object sender, SelectionChangedEventArgs e)
        {
            if (bangHocKy == null || inpNamhoc.SelectedValue == null) return;

            string namHoc = Convert.ToString(inpNamhoc.SelectedValue);
            DataView dsHocKy = new DataView(bangHocKy);
            dsHocKy.RowFilter = "Namhoc = '" + namHoc.Replace("'", "''") + "'";
            inpMahocky.ItemsSource = dsHocKy;
            inpMahocky.SelectedIndex = -1;
        }

        private void LamMoi()
        {
            DanhSach.SelectedItem = null;
            old = null;
            inpMasv.SelectedIndex = -1;
            inpNamhoc.SelectedIndex = -1;
            inpMahocky.ItemsSource = null;
            inpMahocky.SelectedIndex = -1;
            inpMamon.SelectedIndex = -1;
        }

        private void LamMoi_Click(object sender, RoutedEventArgs e) { TaiDuLieu(); }

        private void ChonDong(object sender, SelectionChangedEventArgs e)
        {
            DataRowView row = DanhSach.SelectedItem as DataRowView;
            if (row == null) return;

            old = row;
            inpMasv.SelectedValue = row["Masv"];
            inpNamhoc.SelectedValue = row["Namhoc"];
            inpMahocky.SelectedValue = row["Mahocky"];
            inpMamon.SelectedValue = row["Mamon"];
        }

        private void Them_Click(object sender, RoutedEventArgs e) { Luu(false); }
        private void Sua_Click(object sender, RoutedEventArgs e) { Luu(true); }

        private void Luu(bool sua)
        {
            try
            {
                if (sua && old == null) throw new Exception("Vui lòng chọn dòng cần sửa!");
                if (!sua && old != null) throw new Exception("Nhấn Làm mới trước khi thêm!");

                string maSinhVien = Convert.ToString(inpMasv.SelectedValue);
                string maHocKy = Convert.ToString(inpMahocky.SelectedValue);
                string maMon = Convert.ToString(inpMamon.SelectedValue);

                if (maSinhVien == "") throw new Exception("Vui lòng chọn sinh viên!");
                if (inpNamhoc.SelectedValue == null) throw new Exception("Vui lòng chọn năm học!");
                if (maHocKy == "") throw new Exception("Vui lòng chọn học kỳ!");
                if (maMon == "") throw new Exception("Vui lòng chọn môn học!");

                int count;
                if (sua)
                {
                    count = KetNoi.Ghi("UPDATE DangKyMonHoc SET Masv=@Masv, Mahocky=@Mahocky, Mamon=@Mamon WHERE Masv=@oldMasv AND Mahocky=@oldMahocky AND Mamon=@oldMamon",
                        "@Masv", maSinhVien, "@Mahocky", maHocKy, "@Mamon", maMon,
                        "@oldMasv", old["Masv"], "@oldMahocky", old["Mahocky"], "@oldMamon", old["Mamon"]);
                }
                else
                {
                    count = KetNoi.Ghi("INSERT INTO DangKyMonHoc (Masv, Mahocky, Mamon) VALUES (@Masv, @Mahocky, @Mamon)",
                        "@Masv", maSinhVien, "@Mahocky", maHocKy, "@Mamon", maMon);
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
                int count = KetNoi.Ghi("DELETE FROM DangKyMonHoc WHERE Masv=@oldMasv AND Mahocky=@oldMahocky AND Mamon=@oldMamon",
                    "@oldMasv", old["Masv"], "@oldMahocky", old["Mahocky"], "@oldMamon", old["Mamon"]);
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
