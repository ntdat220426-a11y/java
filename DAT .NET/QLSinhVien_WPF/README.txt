QUAN LY SINH VIEN - WPF C#

Mo QLSinhVien_WPF.csproj trong Visual Studio voi workload .NET desktop development va .NET Framework 4.7.2 targeting pack.

1. Kiem tra chuoi ket noi trong App.config. Mac dinh:
   Data Source=TRINH-LUAN;Initial Catalog=QuanLyHocTapSinhVien;Integrated Security=True
   Neu SQL Server cua ban co ten khac, sua Data Source cho dung.

2. Mo SQL Server Management Studio, chon database QuanLyHocTapSinhVien va chay file TaoBangTaiKhoan.sql.
   File nay tao bang TaiKhoan neu chua co va them hai tai khoan mau neu chua co.

3. Chay ung dung bang F5. Man hinh dang nhap se hien ra dau tien.

Tai khoan mau:
   admin / 123456
   sinhvien / 123456

Tai man hinh dang nhap, chon Tao tai khoan moi de dang ky tai khoan khac.

Sau khi dang nhap thanh cong, ung dung mo MainWindow. Nut Dang xuat se quay lai man hinh dang nhap.

Trang Dang ky mon hoc hien thi nam hoc theo hoc ky da duoc khai bao trong bang HocKy. Hay dam bao bang HocKy co cot Namhoc.

Mat khau trong bai tap nay dang duoc luu dang van ban de don gian hoa viec hoc tap. Khong su dung cach luu nay cho he thong thuc te.

Du an khong kem script/backup co so du lieu. Can co database QuanLyHocTapSinhVien va cac bang SinhVien, MonHoc, HocKy, DangKyMonHoc de su dung day du.
