using System;
using System.Collections.Generic;

namespace HeThongCuuHo.Models
{
    public class QuanLyDonSuaChuaViewModel
    {
        public string TenCuaHang { get; set; } = "";
        public string? TrangThaiFilter { get; set; }
        public string? TuKhoa { get; set; }
        public List<DonSuaChuaCuaHangItem> DanhSachDonSuaChua { get; set; } = new();
    }
}
