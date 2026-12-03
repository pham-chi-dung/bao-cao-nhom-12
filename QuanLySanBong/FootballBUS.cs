using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace QuanLySanBong
{
    public static class FootballBUS
    {
        public static BindingList<Pitch> Pitches { get; private set; }
        public static BindingList<ServiceItem> Services { get; private set; }
        public static BindingList<Booking> Bookings { get; private set; }

        public static event Action DataChanged;

        private static int _pitchCounter = 1;
        private static int _serviceCounter = 1;
        private static int _bookingCounter = 101;

        static FootballBUS()
        {
            Pitches = new BindingList<Pitch>();
            Services = new BindingList<ServiceItem>();
            Bookings = new BindingList<Booking>();
            SeedSampleData();
        }

        public static void RaiseDataChanged()
        {
            if (DataChanged != null)
                DataChanged();
        }

        private static void SeedSampleData()
        {
            Pitches.Add(new Pitch { MaSan = NextPitchId(), TenSan = "Sân 5 - A1 (Cỏ nhân tạo)", LoaiSan = "Sân 5 người", GiaGioThuong = 250000, GiaGioVang = 400000, TrangThai = "Hoạt động" });
            Pitches.Add(new Pitch { MaSan = NextPitchId(), TenSan = "Sân 5 - A2 (Cỏ nhân tạo)", LoaiSan = "Sân 5 người", GiaGioThuong = 250000, GiaGioVang = 400000, TrangThai = "Hoạt động" });
            Pitches.Add(new Pitch { MaSan = NextPitchId(), TenSan = "Sân 7 - B1 (Tiêu chuẩn)", LoaiSan = "Sân 7 người", GiaGioThuong = 450000, GiaGioVang = 650000, TrangThai = "Hoạt động" });
            Pitches.Add(new Pitch { MaSan = NextPitchId(), TenSan = "Sân 7 - B2 (Có mái che)", LoaiSan = "Sân 7 người", GiaGioThuong = 500000, GiaGioVang = 700000, TrangThai = "Hoạt động" });
            Pitches.Add(new Pitch { MaSan = NextPitchId(), TenSan = "Sân 11 - C1 (Sân lớn)", LoaiSan = "Sân 11 người", GiaGioThuong = 900000, GiaGioVang = 1300000, TrangThai = "Bảo trì" });

            Services.Add(new ServiceItem { MaDV = NextServiceId(), TenDV = "Nước suối Aquafina 500ml", DonViTinh = "Chai", DonGia = 10000, SoLuongTon = 150 });
            Services.Add(new ServiceItem { MaDV = NextServiceId(), TenDV = "Nước tăng lực Sting Dâu", DonViTinh = "Chai", DonGia = 15000, SoLuongTon = 90 });
            Services.Add(new ServiceItem { MaDV = NextServiceId(), TenDV = "Nước điện giải Revive", DonViTinh = "Chai", DonGia = 15000, SoLuongTon = 85 });
            Services.Add(new ServiceItem { MaDV = NextServiceId(), TenDV = "Thuê bóng Động Lực số 5", DonViTinh = "Quả", DonGia = 50000, SoLuongTon = 20 });
            Services.Add(new ServiceItem { MaDV = NextServiceId(), TenDV = "Thuê áo tập theo đội (7 áo)", DonViTinh = "Bộ", DonGia = 40000, SoLuongTon = 15 });

            // Lịch mẫu hôm nay
            Booking b1 = new Booking
            {
                MaDatSan = NextBookingId(),
                MaSan = "SAN01",
                TenSan = "Sân 5 - A1 (Cỏ nhân tạo)",
                TenKhach = "FC Anh Em Hà Nội",
                SoDienThoai = "0912345678",
                NgayDat = DateTime.Today,
                GioBatDau = new TimeSpan(16, 30, 0),
                GioKetThuc = new TimeSpan(18, 0, 0),
                TienSan = CalculatePitchFee(Pitches[0], new TimeSpan(16, 30, 0), new TimeSpan(18, 0, 0)),
                TrangThai = "Đang đá"
            };
            b1.DichVuDaGoi.Add(new BookingServiceLine { MaDV = "DV01", TenDV = "Nước suối Aquafina 500ml", SoLuong = 10, DonGia = 10000 });
            Bookings.Add(b1);

            Booking b2 = new Booking
            {
                MaDatSan = NextBookingId(),
                MaSan = "SAN03",
                TenSan = "Sân 7 - B1 (Tiêu chuẩn)",
                TenKhach = "FC Công Nghệ",
                SoDienThoai = "0987654321",
                NgayDat = DateTime.Today,
                GioBatDau = new TimeSpan(19, 0, 0),
                GioKetThuc = new TimeSpan(20, 30, 0),
                TienSan = CalculatePitchFee(Pitches[2], new TimeSpan(19, 0, 0), new TimeSpan(20, 30, 0)),
                TrangThai = "Đã đặt"
            };
            Bookings.Add(b2);
        }

        // =============================================================
        // NGHIỆP VỤ 1: KIỂM TRA TRÙNG LỊCH ĐẶT SÂN
        // =============================================================
        public static bool IsBookingConflict(string maSan, DateTime ngayDat, TimeSpan start, TimeSpan end, out Booking conflictItem)
        {
            conflictItem = Bookings.FirstOrDefault(b =>
                b.MaSan == maSan &&
                b.NgayDat.Date == ngayDat.Date &&
                (b.TrangThai == "Đã đặt" || b.TrangThai == "Đang đá") &&
                start < b.GioKetThuc &&
                end > b.GioBatDau);

            return conflictItem != null;
        }

        // =============================================================
        // NGHIỆP VỤ 2: TÍNH TIỀN TỰ ĐỘNG (GIỜ THƯỜNG VS. GIỜ VÀNG 17h-21h)
        // =============================================================
        public static decimal CalculatePitchFee(Pitch pitch, TimeSpan start, TimeSpan end)
        {
            if (pitch == null || end <= start) return 0;

            int peakStartMin = 17 * 60; // 17:00
            int peakEndMin = 21 * 60;   // 21:00
            decimal total = 0;

            int startMin = (int)start.TotalMinutes;
            int endMin = (int)end.TotalMinutes;

            for (int m = startMin; m < endMin; m++)
            {
                if (m >= peakStartMin && m < peakEndMin)
                    total += pitch.GiaGioVang / 60m;
                else
                    total += pitch.GiaGioThuong / 60m;
            }

            // Làm tròn đến hàng nghìn VNĐ
            return Math.Round(total / 1000m, 0) * 1000m;
        }

        // =============================================================
        // XUẤT HÓA ĐƠN / BÁO CÁO RA FILE CSV
        // =============================================================
        public static void ExportInvoiceCsv(Booking booking, string filePath)
        {
            using (StreamWriter sw = new StreamWriter(filePath, false, new UTF8Encoding(true)))
            {
                sw.WriteLine("HOA DON THANH TOAN SAN BONG DA");
                sw.WriteLine(string.Format("Ma phieu,{0}", booking.MaDatSan));
                sw.WriteLine(string.Format("San bong,{0}", booking.TenSan));
                sw.WriteLine(string.Format("Khach hang,{0} ({1})", booking.TenKhach, booking.SoDienThoai));
                sw.WriteLine(string.Format("Ngay da,{0:dd/MM/yyyy},Khung gio,{1}", booking.NgayDat, booking.KhungGio));
                sw.WriteLine();
                sw.WriteLine("Hang muc,So luong,Don gia,Thanh tien");
                sw.WriteLine(string.Format("Tien thue san ({0}),1,{1},{1}", booking.KhungGio, booking.TienSan.ToString("0", CultureInfo.InvariantCulture)));

                foreach (BookingServiceLine line in booking.DichVuDaGoi)
                {
                    sw.WriteLine(string.Format("\"{0}\",{1},{2},{3}",
                        line.TenDV,
                        line.SoLuong,
                        line.DonGia.ToString("0", CultureInfo.InvariantCulture),
                        line.ThanhTien.ToString("0", CultureInfo.InvariantCulture)));
                }

                sw.WriteLine();
                sw.WriteLine(string.Format("TONG CONG,,,{0}", booking.TongTien.ToString("0", CultureInfo.InvariantCulture)));
            }
        }

        public static string NextPitchId()
        {
            string id;
            do { id = string.Format("SAN{0:D2}", _pitchCounter++); }
            while (Pitches.Any(p => p.MaSan == id));
            return id;
        }

        public static string PeekNextPitchId()
        {
            int n = _pitchCounter;
            while (Pitches.Any(p => p.MaSan == string.Format("SAN{0:D2}", n))) n++;
            return string.Format("SAN{0:D2}", n);
        }

        public static string NextServiceId()
        {
            string id;
            do { id = string.Format("DV{0:D2}", _serviceCounter++); }
            while (Services.Any(s => s.MaDV == id));
            return id;
        }

        public static string PeekNextServiceId()
        {
            int n = _serviceCounter;
            while (Services.Any(s => s.MaDV == string.Format("DV{0:D2}", n))) n++;
            return string.Format("DV{0:D2}", n);
        }

        public static string NextBookingId()
        {
            string id;
            do { id = string.Format("DS{0:D4}", _bookingCounter++); }
            while (Bookings.Any(b => b.MaDatSan == id));
            return id;
        }
    }
}