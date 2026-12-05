
namespace HeThongCuuHo.Models
{
    public class QuanLyHoaDonViewModel
    {
        public string TenCuaHang { get; set; } = string.Empty;
        public string? TuKhoa { get; set; }
        public string? TrangThaiFilter { get; set; }

        public int TongSoHoaDon { get; set; }
        public int SoHoaDonChoThanhToan { get; set; }
        public decimal TongDoanhThu { get; set; }

        public List<HoaDonCuaHangItem> DanhSachHoaDon { get; set; }
            = new List<HoaDonCuaHangItem>();
    }

    public class HoaDonCuaHangItem
    {
        public int MaHD { get; set; }
        public int MaYC { get; set; }
        public int? MaDon { get; set; }

        public string TenKhachHang { get; set; } = string.Empty;
        public string SoDienThoai { get; set; } = string.Empty;
        public string BienSo { get; set; } = string.Empty;
        public string TenPhuongTien { get; set; } = string.Empty;

        public DateTime NgayLap { get; set; }

        public decimal PhiCuuHo { get; set; }
        public decimal TienSuaChua { get; set; }
        public decimal TienPhuTung { get; set; }
        public decimal TongTien { get; set; }

        public string TrangThai { get; set; } = string.Empty;
        public string? TrangThaiSuaChua { get; set; }
    }
}
