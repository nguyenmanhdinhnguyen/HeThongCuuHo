
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HeThongCuuHo.Models
{
    [Table("HoaDon")]
    public class HoaDon
    {
        [Key]
        public int MaHD { get; set; }

        public int MaYC { get; set; }

        public int MaKH { get; set; }

        public int MaCH { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PhiCuuHo { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TienSuaChua { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TienPhuTung { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ChiPhiKhac { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        [Column(TypeName = "decimal(38,2)")]
        public decimal TongTien { get; set; }

        public DateTime NgayLap { get; set; }

        [StringLength(30)]
        public string TrangThai { get; set; } = "Chờ thanh toán";

        [StringLength(500)]
        public string? GhiChu { get; set; }

        [ForeignKey("MaYC")]
        public virtual YeuCauCuuHo? YeuCauCuuHo { get; set; }

        [ForeignKey("MaKH")]
        public virtual KhachHang? KhachHang { get; set; }

        [ForeignKey("MaCH")]
        public virtual CuaHang? CuaHang { get; set; }

        public virtual ICollection<ThanhToanCuuHo> ThanhToanCuuHos { get; set; }
            = new List<ThanhToanCuuHo>();

        public decimal KhoangCach { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal DonGiaMoiKm { get; set; }

        public virtual ICollection<ChiTietHoaDon> ChiTietHoaDons { get; set; }
            = new List<ChiTietHoaDon>();
    }
}
