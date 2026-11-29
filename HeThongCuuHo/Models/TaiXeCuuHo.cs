using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HeThongCuuHo.Models
{
    [Table("TaiXeCuuHo")]
    public class TaiXeCuuHo
    {
        [Key]
        public int MaTX { get; set; }

        public int? MaTK { get; set; }

        [Required]
        [StringLength(100)]
        public string HoTen { get; set; } = string.Empty;

        [StringLength(15)]
        public string? SoDienThoai { get; set; }

        [StringLength(50)]
        public string? LoaiXeCuuHo { get; set; }

        [StringLength(30)]
        public string? TrangThai { get; set; }
    }
}