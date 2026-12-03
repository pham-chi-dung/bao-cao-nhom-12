using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;

namespace QuanLySanBong
{
    public class Pitch : INotifyPropertyChanged
    {
        private string _maSan;
        private string _tenSan;
        private string _loaiSan;
        private decimal _giaGioThuong;
        private decimal _giaGioVang;
        private string _trangThai;
        private string _hinhAnh;

        public string MaSan
        {
            get { return _maSan; }
            set { _maSan = value; OnPropertyChanged(); }
        }

        public string TenSan
        {
            get { return _tenSan; }
            set { _tenSan = value; OnPropertyChanged(); }
        }

        public string LoaiSan
        {
            get { return _loaiSan; }
            set { _loaiSan = value; OnPropertyChanged(); }
        }

        public decimal GiaGioThuong
        {
            get { return _giaGioThuong; }
            set { _giaGioThuong = value; OnPropertyChanged(); }
        }

        public decimal GiaGioVang
        {
            get { return _giaGioVang; }
            set { _giaGioVang = value; OnPropertyChanged(); }
        }

        public string TrangThai
        {
            get { return _trangThai; }
            set { _trangThai = value; OnPropertyChanged(); }
        }

        public string HinhAnh
        {
            get { return _hinhAnh; }
            set
            {
                _hinhAnh = value;
                OnPropertyChanged();
                OnPropertyChanged("TenFileAnh");
            }
        }

        public string TenFileAnh
        {
            get
            {
                return string.IsNullOrWhiteSpace(_hinhAnh)
                    ? "(Chưa có ảnh)"
                    : Path.GetFileName(_hinhAnh);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string prop = null)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
        }
    }

    public class ServiceItem : INotifyPropertyChanged
    {
        private string _maDV;
        private string _tenDV;
        private string _donViTinh;
        private decimal _donGia;
        private int _soLuongTon;

        public string MaDV
        {
            get { return _maDV; }
            set { _maDV = value; OnPropertyChanged(); }
        }

        public string TenDV
        {
            get { return _tenDV; }
            set { _tenDV = value; OnPropertyChanged(); }
        }

        public string DonViTinh
        {
            get { return _donViTinh; }
            set { _donViTinh = value; OnPropertyChanged(); }
        }

        public decimal DonGia
        {
            get { return _donGia; }
            set { _donGia = value; OnPropertyChanged(); }
        }

        public int SoLuongTon
        {
            get { return _soLuongTon; }
            set { _soLuongTon = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string prop = null)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
        }
    }

    public class BookingServiceLine
    {
        public string MaDV { get; set; }
        public string TenDV { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public decimal ThanhTien { get { return SoLuong * DonGia; } }
    }

    public class Booking : INotifyPropertyChanged
    {
        private string _trangThai;
        private decimal _tienSan;

        public string MaDatSan { get; set; }
        public string MaSan { get; set; }
        public string TenSan { get; set; }
        public string TenKhach { get; set; }
        public string SoDienThoai { get; set; }
        public DateTime NgayDat { get; set; }
        public TimeSpan GioBatDau { get; set; }
        public TimeSpan GioKetThuc { get; set; }

        public string KhungGio
        {
            get { return string.Format("{0:hh\\:mm} - {1:hh\\:mm}", GioBatDau, GioKetThuc); }
        }

        public decimal TienSan
        {
            get { return _tienSan; }
            set
            {
                _tienSan = value;
                OnPropertyChanged();
                OnPropertyChanged("TongTien");
            }
        }

        public List<BookingServiceLine> DichVuDaGoi { get; set; } = new List<BookingServiceLine>();

        public decimal TienDichVu
        {
            get { return DichVuDaGoi.Sum(x => x.ThanhTien); }
        }

        public decimal TongTien
        {
            get { return TienSan + TienDichVu; }
        }

        public string TrangThai
        {
            get { return _trangThai; }
            set { _trangThai = value; OnPropertyChanged(); }
        }

        public void NotifyTotalsChanged()
        {
            OnPropertyChanged("TienDichVu");
            OnPropertyChanged("TongTien");
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string prop = null)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
        }
    }

    public class RevenueStatItem
    {
        public string LoaiSan { get; set; }
        public int SoLuotDat { get; set; }
        public decimal DoanhThuSan { get; set; }
        public decimal DoanhThuDichVu { get; set; }
        public decimal TongDoanhThu { get { return DoanhThuSan + DoanhThuDichVu; } }
    }
}