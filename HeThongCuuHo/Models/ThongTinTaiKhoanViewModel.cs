
using System.ComponentModel.DataAnnotations;

namespace HeThongCuuHo.Models
{
    public class ThongTinTaiKhoanViewModel
    {
        public int MaTK { get; set; }

        public string TenDangNhap { get; set; } = string.Empty;

        public string VaiTro { get; set; } = string.Empty;

        public bool TrangThai { get; set; }

        public int? MaKH { get; set; }

        public int? MaCH { get; set; }

        [StringLength(100)]
        public string? HoTen { get; set; }

        [StringLength(15)]
        public string? SoDienThoai { get; set; }

        [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
        [StringLength(100)]
        public string? Email { get; set; }

        [StringLength(150)]
        public string? TenCH { get; set; }

        [StringLength(255)]
        public string? DiaChi { get; set; }
    }
}
