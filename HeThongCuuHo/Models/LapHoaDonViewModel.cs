
using System.ComponentModel.DataAnnotations;

namespace HeThongCuuHo.Models
{
    public class LapHoaDonViewModel
    {
        public int MaYC { get; set; }

        public int MaKH { get; set; }

        public int MaCH { get; set; }

        public string? TenKhachHang { get; set; }

        public string? TenPhuongTien { get; set; }

        public string? BienSo { get; set; }

        public string? TenCuaHang { get; set; }

        public decimal KhoangCach { get; set; }

        public decimal DonGiaMoiKm { get; set; } = 15000;

        public decimal PhiCuuHo => KhoangCach * DonGiaMoiKm;

        public decimal TienSuaChua { get; set; }

        public List<ChiTietHoaDonViewModel> DanhSachChiTiet { get; set; }
            = new List<ChiTietHoaDonViewModel>();

        public decimal TienPhuTung => DanhSachChiTiet.Sum(x => x.SoLuong * x.DonGia);

        public decimal TongTien => PhiCuuHo + TienSuaChua + TienPhuTung;

        public string? GhiChu { get; set; }
    }

    public class ChiTietHoaDonViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập tên phụ tùng hoặc dịch vụ.")]
        public string TenHangHoa { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Số lượng phải lớn hơn 0.")]
        public int SoLuong { get; set; } = 1;

        [Range(0, double.MaxValue, ErrorMessage = "Đơn giá không hợp lệ.")]
        public decimal DonGia { get; set; }
    }
}
