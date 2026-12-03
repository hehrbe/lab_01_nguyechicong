
using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab01_03
{
    // ================= PERSON =================
    public class Person
    {
        public string MaSo { get; set; }
        public string HoTen { get; set; }
        public string Khoa { get; set; }

        public Person(string maSo, string hoTen, string khoa)
        {
            MaSo = maSo;
            HoTen = hoTen;
            Khoa = khoa;
        }

        public override string ToString()
        {
            return $"Ma so: {MaSo}, Ho ten: {HoTen}, Khoa: {Khoa}";
        }
    }

    // ================= STUDENT =================
    public class Student : Person
    {
        public double DiemTB { get; set; }
        public string? SoDienThoai { get; set; }

        public Student(string maSo, string hoTen, string khoa,
            double diemTB, string? soDienThoai)
            : base(maSo, hoTen, khoa)
        {
            DiemTB = diemTB;
            SoDienThoai = soDienThoai;
        }

        public override string ToString()
        {
            return base.ToString()
                + $", Diem TB: {DiemTB:0.00}, SDT: {SoDienThoai ?? "Chua co"}";
        }
    }

    // ================= TEACHER =================
    public class Teacher : Person
    {
        public string ChuyenMon { get; set; }

        public Teacher(string maSo, string hoTen, string khoa,
            string chuyenMon)
            : base(maSo, hoTen, khoa)
        {
            ChuyenMon = chuyenMon;
        }

        public override string ToString()
        {
            return base.ToString() + $", Chuyen mon: {ChuyenMon}";
        }
    }

    // ================= PROGRAM =================
    internal class Program
    {
        // Danh sach chung
        static List<Person> danhSach = new List<Person>();

        static void Main(string[] args)
        {
            bool tiepTuc = true;

            while (tiepTuc)
            {
                Console.WriteLine("\n===== QUAN LY SINH VIEN VA GIANG VIEN =====");
                Console.WriteLine("1. Them sinh vien");
                Console.WriteLine("2. Them giao vien");
                Console.WriteLine("3. Xuat danh sach sinh vien");
                Console.WriteLine("4. Xuat danh sach giao vien");
                Console.WriteLine("5. So luong tung danh sach");
                Console.WriteLine("6. Xuat sinh vien thuoc khoa CNTT");
                Console.WriteLine("7. Xuat giao vien co chuyen mon chua Lap trinh");
                Console.WriteLine("8. Xuat sinh vien co diem TB cao nhat thuoc khoa CNTT");
                Console.WriteLine("9. Thong ke so luong theo tung xep loai hoc luc");
                Console.WriteLine("0. Thoat");

                Console.Write("Chon chuc nang: ");
                string? luaChon = Console.ReadLine();

                switch (luaChon)
                {
                    case "1":
                        ThemSinhVien();
                        break;

                    case "2":
                        ThemGiaoVien();
                        break;

                    case "3":
                        XuatDanhSachSV();
                        break;

                    case "4":
                        XuatDanhSachGV();
                        break;

                    case "5":
                        SoLuongDanhSach();
                        break;

                    case "6":
                        XuatSinhVienCNTT();
                        break;

                    case "7":
                        XuatGiaoVienLapTrinh();
                        break;

                    case "8":
                        SinhVienDiemCaoNhat();
                        break;

                    case "9":
                        ThongKeXepLoai();
                        break;

                    case "0":
                        tiepTuc = false;
                        Console.WriteLine("Da thoat chuong trinh!");
                        break;

                    default:
                        Console.WriteLine("Lua chon khong hop le!");
                        break;
                }

                if (tiepTuc)
                {
                    Console.WriteLine("\nNhan phim bat ky de tiep tuc...");
                    Console.ReadKey();
                }
            }
        }

        // ================= THEM SINH VIEN =================
        static void ThemSinhVien()
        {
            Console.WriteLine("\n--- THEM SINH VIEN ---");

            Console.Write("Ma so: ");
            string maSo = Console.ReadLine() ?? "";

            if (danhSach.Any(x => x.MaSo.Equals(
                maSo, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine("Ma so da ton tai!");
                return;
            }

            Console.Write("Ho ten: ");
            string hoTen = Console.ReadLine() ?? "";

            Console.Write("Khoa: ");
            string khoa = Console.ReadLine() ?? "";

            double diemTB = NhapSoThuc(
                "Diem trung binh (0-10): ", 0, 10);

            Console.Write("So dien thoai (co the bo trong): ");
            string? sdt = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(sdt))
                sdt = null;

            Student sv = new Student(
                maSo, hoTen, khoa, diemTB, sdt);

            danhSach.Add(sv);

            Console.WriteLine("Them sinh vien thanh cong!");
        }

        // ================= THEM GIAO VIEN =================
        static void ThemGiaoVien()
        {
            Console.WriteLine("\n--- THEM GIAO VIEN ---");

            Console.Write("Ma so: ");
            string maSo = Console.ReadLine() ?? "";

            if (danhSach.Any(x => x.MaSo.Equals(
                maSo, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine("Ma so da ton tai!");
                return;
            }

            Console.Write("Ho ten: ");
            string hoTen = Console.ReadLine() ?? "";

            Console.Write("Khoa: ");
            string khoa = Console.ReadLine() ?? "";

            Console.Write("Chuyen mon: ");
            string chuyenMon = Console.ReadLine() ?? "";

            Teacher gv = new Teacher(
                maSo, hoTen, khoa, chuyenMon);

            danhSach.Add(gv);

            Console.WriteLine("Them giao vien thanh cong!");
        }

        // ================= XUAT DANH SACH SINH VIEN =================
        static void XuatDanhSachSV()
        {
            Console.WriteLine("\n--- DANH SACH SINH VIEN ---");

            var ds = danhSach.OfType<Student>();

            if (!ds.Any())
            {
                Console.WriteLine("Khong co sinh vien!");
                return;
            }

            foreach (var sv in ds)
            {
                Console.WriteLine(sv);
            }
        }

        // ================= XUAT DANH SACH GIAO VIEN =================
        static void XuatDanhSachGV()
        {
            Console.WriteLine("\n--- DANH SACH GIAO VIEN ---");

            var ds = danhSach.OfType<Teacher>();

            if (!ds.Any())
            {
                Console.WriteLine("Khong co giao vien!");
                return;
            }

            foreach (var gv in ds)
            {
                Console.WriteLine(gv);
            }
        }

        // ================= SO LUONG DANH SACH =================
        static void SoLuongDanhSach()
        {
            int soSV = danhSach.OfType<Student>().Count();
            int soGV = danhSach.OfType<Teacher>().Count();

            Console.WriteLine("\n--- SO LUONG DANH SACH ---");
            Console.WriteLine("Tong so sinh vien: " + soSV);
            Console.WriteLine("Tong so giao vien: " + soGV);
        }

        // ================= SINH VIEN KHOA CNTT =================
        static void XuatSinhVienCNTT()
        {
            Console.WriteLine("\n--- SINH VIEN KHOA CNTT ---");

            var ketQua = danhSach.OfType<Student>()
                .Where(x => x.Khoa.Equals(
                    "CNTT", StringComparison.OrdinalIgnoreCase));

            if (!ketQua.Any())
            {
                Console.WriteLine("Khong co sinh vien khoa CNTT!");
                return;
            }

            foreach (var sv in ketQua)
            {
                Console.WriteLine(sv);
            }
        }

        // ================= GIAO VIEN LAP TRINH =================
        static void XuatGiaoVienLapTrinh()
        {
            Console.WriteLine("\n--- GIAO VIEN CHUYEN MON LAP TRINH ---");

            var ketQua = danhSach.OfType<Teacher>()
                .Where(x => x.ChuyenMon.Contains(
                    "lap trinh", StringComparison.OrdinalIgnoreCase)
                    || x.ChuyenMon.Contains(
                    "lập trình", StringComparison.OrdinalIgnoreCase));

            if (!ketQua.Any())
            {
                Console.WriteLine("Khong co giao vien phu hop!");
                return;
            }

            foreach (var gv in ketQua)
            {
                Console.WriteLine(gv);
            }
        }

        // ================= SINH VIEN DIEM CAO NHAT CNTT =================
        static void SinhVienDiemCaoNhat()
        {
            Console.WriteLine("\n--- SINH VIEN DIEM CAO NHAT KHOA CNTT ---");

            var ketQua = danhSach.OfType<Student>()
                .Where(x => x.Khoa.Equals(
                    "CNTT", StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(x => x.DiemTB)
                .FirstOrDefault();

            if (ketQua == null)
            {
                Console.WriteLine("Khong co sinh vien khoa CNTT!");
                return;
            }

            Console.WriteLine(ketQua);
        }

        // ================= XEP LOAI HOC LUC =================
        static string XepLoai(double diemTB)
        {
            if (diemTB >= 9)
                return "Xuat sac";
            else if (diemTB >= 8)
                return "Gioi";
            else if (diemTB >= 6.5)
                return "Kha";
            else if (diemTB >= 5)
                return "Trung binh";
            else
                return "Yeu";
        }

        // ================= THONG KE XEP LOAI =================
        static void ThongKeXepLoai()
        {
            Console.WriteLine("\n--- THONG KE XEP LOAI HOC LUC ---");

            var thongKe = danhSach.OfType<Student>()
                .GroupBy(x => XepLoai(x.DiemTB));

            if (!thongKe.Any())
            {
                Console.WriteLine("Khong co sinh vien!");
                return;
            }

            foreach (var nhom in thongKe)
            {
                Console.WriteLine(
                    "Xep loai: {0,-15} | So luong: {1}",
                    nhom.Key,
                    nhom.Count());
            }
        }

        // ================= NHAP DIEM =================
        static double NhapSoThuc(
            string thongBao, double min, double max)
        {
            double gtri;

            while (true)
            {
                Console.Write(thongBao);

                if (double.TryParse(
                    Console.ReadLine(), out gtri)
                    && !double.IsNaN(gtri)
                    && !double.IsInfinity(gtri)
                    && gtri >= min && gtri <= max)
                {
                    return gtri;
                }

                Console.WriteLine(
                    "Gia tri khong hop le! Vui long nhap lai.");
            }
        }
    }
}
