using System;

namespace HeThongCuuHo.Models
{
    public class TrangThaiSuaChuaViewModel
    {
        public int MaDon { get; set; }
        public int? MaYC { get; set; }
        public string BienSo { get; set; } = "";
        public string TenPhuongTien { get; set; } = "";
        public string TenCuaHang { get; set; } = "";
        public DateTime? NgayTiepNhan { get; set; }
        public DateTime? NgayHoanThanh { get; set; }
        public decimal? TongTien { get; set; }
        public string? TrangThai { get; set; }
        public int? MaHD { get; set; }
    }
}