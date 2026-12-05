
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HeThongCuuHo.Models
{
    [Table("ThanhToanCuuHo")]
    public class ThanhToanCuuHo
    {
        [Key]
        public int MaTTCuuHo { get; set; }

        public int MaHD { get; set; }

        [Required]
        [StringLength(50)]
        public string PhuongThuc { get; set; } = "Tiền mặt";

        [Column(TypeName = "decimal(18,2)")]
        public decimal SoTien { get; set; }

        public DateTime? ThoiGianThanhToan { get; set; }

        [StringLength(30)]
        public string TrangThai { get; set; } = "Chờ xác nhận";

        [StringLength(100)]
        public string? MaGiaoDich { get; set; }

        [StringLength(500)]
        public string? GhiChu { get; set; }

        [ForeignKey("MaHD")]
        public virtual HoaDon? HoaDon { get; set; }
    }
}
