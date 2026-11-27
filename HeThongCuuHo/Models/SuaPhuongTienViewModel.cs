
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HeThongCuuHo.Models
{
    public class SuaPhuongTienViewModel
    {
        public int MaPT { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn loại phương tiện.")]
        public int MaLoaiPT { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập biển số.")]
        [StringLength(20, ErrorMessage = "Biển số không được vượt quá 20 ký tự.")]
        public string BienSo { get; set; } = string.Empty;

        [StringLength(50)]
        public string? HangXe { get; set; }

        [StringLength(50)]
        public string? DongXe { get; set; }

        [StringLength(30)]
        public string? MauSac { get; set; }

        public List<SelectListItem> DanhSachLoaiPhuongTien { get; set; } = new();
    }
}
