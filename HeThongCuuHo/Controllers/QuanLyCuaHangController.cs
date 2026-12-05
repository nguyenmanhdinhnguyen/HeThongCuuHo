
using System.Globalization;
using System.Text.Json;
using System.Net.Http;
using HeThongCuuHo.Data;
using HeThongCuuHo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace HeThongCuuHo.Controllers
{
    [Authorize(Roles = "ChuCuaHang")]
    public class QuanLyCuaHangController : Controller
    {
        private readonly DBHeThongCuuHoContext _context;

        public QuanLyCuaHangController(DBHeThongCuuHoContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var maTKClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(maTKClaim, out int maTK))
                return RedirectToAction("DangNhap", "TaiKhoan");

            var thongTin = await (
                from chu in _context.ChuCuaHang
                join cuaHang in _context.CuaHang
                    on chu.MaCH equals cuaHang.MaCH
                where chu.MaTK == maTK
                select new ChuCuaHangDashboardViewModel
                {
                    TenCuaHang = cuaHang.TenCH,
                    DiaChi = cuaHang.DiaChi,
                    SoDienThoai = cuaHang.SoDienThoai,
                    TrangThai = cuaHang.TrangThai
                }
            ).FirstOrDefaultAsync();

            if (thongTin == null)
                return NotFound("Không tìm thấy cửa hàng của tài khoản này.");

            return View(thongTin);
        }

        public async Task<IActionResult> YeuCauCuuHo()
        {
            var maTKClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(maTKClaim, out int maTK))
                return RedirectToAction("DangNhap", "TaiKhoan");

            var chuCuaHang = await _context.ChuCuaHang
                .FirstOrDefaultAsync(x => x.MaTK == maTK);

            if (chuCuaHang == null)
                return NotFound("Không tìm thấy thông tin chủ cửa hàng.");

            int maCH = chuCuaHang.MaCH;

            var cuaHang = await _context.CuaHang
                .FirstOrDefaultAsync(x => x.MaCH == maCH);

            if (cuaHang == null)
                return NotFound("Không tìm thấy cửa hàng.");

            var model = new QuanLyYeuCauCuaHangViewModel
            {
                TenCuaHang = cuaHang.TenCH
            };

            model.DanhSachCuuHo = await (
                from yc in _context.YeuCauCuuHo
                join kh in _context.KhachHang
                    on yc.MaKH equals kh.MaKH
                join pt in _context.PhuongTien
                    on yc.MaPT equals pt.MaPT
                join loai in _context.LoaiPhuongTien
                    on pt.MaLoaiPT equals loai.MaLoaiPT
                where yc.MaCH == maCH
                orderby yc.ThoiGianYeuCau descending
                select new YeuCauCuuHoCuaHangItem
                {
                    MaYC = yc.MaYC,
                    TenKhachHang = kh.HoTen,
                    SoDienThoai = kh.SoDienThoai,
                    BienSo = pt.BienSo,
                    TenPhuongTien = loai.TenLoai,
                    DiaDiem = yc.DiaDiem,
                    MoTaSuCo = yc.MoTaSuCo,
                    HinhThucHoTro = yc.HinhThucHoTro,
                    MucDoUuTien = yc.MucDoUuTien,
                    TrangThai = yc.TrangThai,
                    ThoiGianYeuCau = yc.ThoiGianYeuCau
                }
            ).ToListAsync();

            model.DanhSachSuaChua = await (
                from don in _context.DonSuaChua
                join kh in _context.KhachHang
                    on don.MaKH equals kh.MaKH
                join pt in _context.PhuongTien
                    on don.MaPT equals pt.MaPT
                join loai in _context.LoaiPhuongTien
                    on pt.MaLoaiPT equals loai.MaLoaiPT
                where don.MaCH == maCH
                orderby don.NgayTiepNhan descending
                select new DonSuaChuaCuaHangItem
                {
                    MaDon = don.MaDon,
                    TenKhachHang = kh.HoTen,
                    SoDienThoai = kh.SoDienThoai,
                    BienSo = pt.BienSo,
                    TenPhuongTien = loai.TenLoai,
                    NgayTiepNhan = don.NgayTiepNhan,
                    NgayHoanThanh = don.NgayHoanThanh,
                    TongTien = don.TongTien,
                    TrangThai = don.TrangThai
                }
            ).ToListAsync();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhatTrangThaiCuuHo(int maYC, string trangThai)
        {
            var maTKClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(maTKClaim, out int maTK))
                return RedirectToAction("DangNhap", "TaiKhoan");

            var chuCuaHang = await _context.ChuCuaHang
                .FirstOrDefaultAsync(x => x.MaTK == maTK);

            if (chuCuaHang == null)
                return NotFound("Không tìm thấy thông tin chủ cửa hàng.");

            var cacTrangThaiHopLe = new[]
            {
                "Chờ tiếp nhận",
                "Đang cứu hộ",
                "Đã mang về tiệm"
            };

            if (!cacTrangThaiHopLe.Contains(trangThai))
            {
                TempData["ThongBaoLoi"] = "Trạng thái cứu hộ không hợp lệ.";
                return RedirectToAction(nameof(YeuCauCuuHo));
            }

            var yeuCau = await _context.YeuCauCuuHo
                .FirstOrDefaultAsync(x =>
                    x.MaYC == maYC &&
                    x.MaCH == chuCuaHang.MaCH);

            if (yeuCau == null)
                return NotFound("Không tìm thấy yêu cầu cứu hộ thuộc cửa hàng này.");

            yeuCau.TrangThai = trangThai;

            if (trangThai == "Đã mang về tiệm")
            {
                bool daCoDonSuaChua = await _context.DonSuaChua
                    .AnyAsync(x => x.MaYC == yeuCau.MaYC);

                if (!daCoDonSuaChua)
                {
                    var donSuaChua = new DonSuaChua
                    {
                        MaYC = yeuCau.MaYC,
                        MaKH = yeuCau.MaKH,
                        MaCH = chuCuaHang.MaCH,
                        MaPT = yeuCau.MaPT,
                        NgayTiepNhan = DateTime.Now,
                        TrangThai = "Đang sửa chữa",
                        TongTien = 0
                    };

                    _context.DonSuaChua.Add(donSuaChua);
                }
            }

            await _context.SaveChangesAsync();

            TempData["ThongBao"] = trangThai == "Đã mang về tiệm"
                ? "Đã chuyển yêu cầu sang đơn sửa chữa."
                : "Cập nhật trạng thái cứu hộ thành công.";

            return RedirectToAction(nameof(YeuCauCuuHo));
        }

        [HttpGet]
        public async Task<IActionResult> QuanLyDonSuaChua(string? trangThai, string? tuKhoa)
        {
            var maTKClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(maTKClaim, out int maTK))
                return RedirectToAction("DangNhap", "TaiKhoan");

            var chuCuaHang = await _context.ChuCuaHang
                .FirstOrDefaultAsync(x => x.MaTK == maTK);

            if (chuCuaHang == null)
                return NotFound("Không tìm thấy thông tin chủ cửa hàng.");

            var cuaHang = await _context.CuaHang
                .FirstOrDefaultAsync(x => x.MaCH == chuCuaHang.MaCH);

            if (cuaHang == null)
                return NotFound("Không tìm thấy cửa hàng.");

            var query =
                from don in _context.DonSuaChua
                join yc in _context.YeuCauCuuHo
                    on don.MaYC equals (int?)yc.MaYC
                join kh in _context.KhachHang
                    on don.MaKH equals kh.MaKH
                join pt in _context.PhuongTien
                    on don.MaPT equals pt.MaPT
                join loai in _context.LoaiPhuongTien
                    on pt.MaLoaiPT equals loai.MaLoaiPT
                where don.MaCH == chuCuaHang.MaCH
                    && yc.TrangThai == "Đã mang về tiệm"
                orderby don.NgayTiepNhan descending
                select new DonSuaChuaCuaHangItem
                {
                    MaDon = don.MaDon,
                    MaYC = don.MaYC,
                    TenKhachHang = kh.HoTen,
                    SoDienThoai = kh.SoDienThoai,
                    BienSo = pt.BienSo,
                    TenPhuongTien = loai.TenLoai,
                    NgayTiepNhan = don.NgayTiepNhan,
                    NgayHoanThanh = don.NgayHoanThanh,
                    TongTien = don.TongTien,
                    TrangThai = don.TrangThai
                };

            if (!string.IsNullOrWhiteSpace(trangThai))
                query = query.Where(x => x.TrangThai == trangThai);

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                tuKhoa = tuKhoa.Trim();

                query = query.Where(x =>
                    x.TenKhachHang.Contains(tuKhoa) ||
                    x.SoDienThoai.Contains(tuKhoa) ||
                    x.BienSo.Contains(tuKhoa) ||
                    x.MaDon.ToString().Contains(tuKhoa));
            }

            var danhSach = await query.ToListAsync();

            var model = new QuanLyDonSuaChuaViewModel
            {
                TenCuaHang = cuaHang.TenCH,
                TrangThaiFilter = trangThai,
                TuKhoa = tuKhoa,
                DanhSachDonSuaChua = danhSach
            };

            return View("DonSuaChua", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhatTrangThaiDonSuaChua(int maDon, string trangThai)
        {
            var maTKClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(maTKClaim, out int maTK))
                return RedirectToAction("DangNhap", "TaiKhoan");

            var chuCuaHang = await _context.ChuCuaHang
                .FirstOrDefaultAsync(x => x.MaTK == maTK);

            if (chuCuaHang == null)
                return NotFound("Không tìm thấy thông tin chủ cửa hàng.");

            var cacTrangThaiHopLe = new[]
            {
                "Đang sửa chữa",
                "Sẵn sàng nhận",
                "Đã nhận"
            };

            if (!cacTrangThaiHopLe.Contains(trangThai))
            {
                TempData["ThongBaoLoi"] = "Trạng thái sửa chữa không hợp lệ.";
                return RedirectToAction(nameof(QuanLyDonSuaChua));
            }

            var donSuaChua = await _context.DonSuaChua
                .FirstOrDefaultAsync(x =>
                    x.MaDon == maDon &&
                    x.MaCH == chuCuaHang.MaCH);

            if (donSuaChua == null)
                return NotFound("Không tìm thấy đơn sửa chữa thuộc cửa hàng này.");

            var yeuCau = await _context.YeuCauCuuHo
                .FirstOrDefaultAsync(x =>
                    x.MaYC == donSuaChua.MaYC &&
                    x.MaCH == chuCuaHang.MaCH &&
                    x.TrangThai == "Đã mang về tiệm");

            if (yeuCau == null)
            {
                TempData["ThongBaoLoi"] = "Yêu cầu cứu hộ chưa được mang về tiệm.";
                return RedirectToAction(nameof(QuanLyDonSuaChua));
            }

            donSuaChua.TrangThai = trangThai;

            if (trangThai == "Đã nhận" && donSuaChua.NgayHoanThanh == null)
                donSuaChua.NgayHoanThanh = DateTime.Now;

            await _context.SaveChangesAsync();

            TempData["ThongBao"] = "Cập nhật trạng thái đơn sửa chữa thành công.";

            return RedirectToAction(nameof(QuanLyDonSuaChua));
        }

        [HttpGet]
        public async Task<IActionResult> LapHoaDon(int maYC)
        {
            var maTKClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(maTKClaim, out int maTK))
                return RedirectToAction("DangNhap", "TaiKhoan");

            var chuCuaHang = await _context.ChuCuaHang
                .FirstOrDefaultAsync(x => x.MaTK == maTK);

            if (chuCuaHang == null)
                return NotFound("Không tìm thấy thông tin chủ cửa hàng.");

            var donSuaChua = await _context.DonSuaChua
                .FirstOrDefaultAsync(x =>
                    x.MaYC == maYC &&
                    x.MaCH == chuCuaHang.MaCH &&
                    (x.TrangThai == "Sẵn sàng nhận" ||
                     x.TrangThai == "Đã nhận"));

            if (donSuaChua == null)
                return NotFound("Không tìm thấy đơn sửa chữa đủ điều kiện lập hóa đơn.");

            if (await _context.HoaDon.AnyAsync(x => x.MaYC == maYC))
            {
                TempData["ThongBaoLoi"] = "Yêu cầu này đã có hóa đơn.";
                return RedirectToAction(nameof(HoaDon));
            }

            var thongTin = await (
                from yc in _context.YeuCauCuuHo
                join kh in _context.KhachHang
                    on yc.MaKH equals kh.MaKH
                join pt in _context.PhuongTien
                    on yc.MaPT equals pt.MaPT
                join loai in _context.LoaiPhuongTien
                    on pt.MaLoaiPT equals loai.MaLoaiPT
                join ch in _context.CuaHang
                    on donSuaChua.MaCH equals ch.MaCH
                where yc.MaYC == maYC &&
                      yc.MaCH == chuCuaHang.MaCH
                select new
                {
                    yc.MaYC,
                    yc.MaKH,
                    yc.MaCH,
                    ViDoKhachHang = yc.ViDo,
                    KinhDoKhachHang = yc.KinhDo,
                    ViDoCuaHang = ch.ViDo,
                    KinhDoCuaHang = ch.KinhDo,
                    kh.HoTen,
                    pt.BienSo,
                    TenPhuongTien = loai.TenLoai,
                    ch.TenCH
                }
            ).FirstOrDefaultAsync();

            if (thongTin == null)
                return NotFound("Không tìm thấy thông tin lập hóa đơn.");

            double viDoCuaHang = Convert.ToDouble(thongTin.ViDoCuaHang);
            double kinhDoCuaHang = Convert.ToDouble(thongTin.KinhDoCuaHang);
            double viDoKhachHang = Convert.ToDouble(thongTin.ViDoKhachHang);
            double kinhDoKhachHang = Convert.ToDouble(thongTin.KinhDoKhachHang);

            if (!ToaDoHopLe(viDoCuaHang, kinhDoCuaHang) ||
                !ToaDoHopLe(viDoKhachHang, kinhDoKhachHang))
            {
                TempData["ThongBaoLoi"] = "Tọa độ cửa hàng hoặc khách hàng không hợp lệ.";
                return RedirectToAction(nameof(HoaDon));
            }

            var khoangCach = await TinhKhoangCachKm(
                kinhDoCuaHang,
                viDoCuaHang,
                kinhDoKhachHang,
                viDoKhachHang
            );

            if (khoangCach == null)
            {
                TempData["ThongBaoLoi"] = "Không thể tính khoảng cách đường bộ. Vui lòng kiểm tra tọa độ và kết nối OSRM.";
                return RedirectToAction(nameof(HoaDon));
            }

            var model = new LapHoaDonViewModel
            {
                MaYC = thongTin.MaYC,
                MaKH = Convert.ToInt32(thongTin.MaKH),
                MaCH = Convert.ToInt32(thongTin.MaCH),
                TenKhachHang = thongTin.HoTen,
                TenPhuongTien = thongTin.TenPhuongTien,
                BienSo = thongTin.BienSo,
                TenCuaHang = thongTin.TenCH,
                KhoangCach = khoangCach.Value,
                DonGiaMoiKm = 15000,
                DanhSachChiTiet = new List<ChiTietHoaDonViewModel>
                {
                    new ChiTietHoaDonViewModel()
                }
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GuiHoaDon(LapHoaDonViewModel model)
        {
            var maTKClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(maTKClaim, out int maTK))
                return RedirectToAction("DangNhap", "TaiKhoan");

            var chuCuaHang = await _context.ChuCuaHang
                .FirstOrDefaultAsync(x => x.MaTK == maTK);

            if (chuCuaHang == null)
                return NotFound("Không tìm thấy thông tin chủ cửa hàng.");

            var donSuaChua = await _context.DonSuaChua
                .FirstOrDefaultAsync(x =>
                    x.MaYC == model.MaYC &&
                    x.MaCH == chuCuaHang.MaCH &&
                    (x.TrangThai == "Sẵn sàng nhận" ||
                     x.TrangThai == "Đã nhận"));

            if (donSuaChua == null)
            {
                TempData["ThongBaoLoi"] = "Đơn sửa chữa chưa ở trạng thái Sẵn sàng nhận hoặc Đã nhận.";
                return RedirectToAction(nameof(HoaDon));
            }

            var yeuCau = await _context.YeuCauCuuHo
                .FirstOrDefaultAsync(x =>
                    x.MaYC == model.MaYC &&
                    x.MaCH == chuCuaHang.MaCH);

            if (yeuCau == null)
                return NotFound("Yêu cầu cứu hộ không thuộc cửa hàng này.");

            if (await _context.HoaDon.AnyAsync(x => x.MaYC == model.MaYC))
            {
                TempData["ThongBaoLoi"] = "Yêu cầu này đã có hóa đơn.";
                return RedirectToAction(nameof(HoaDon));
            }

            if (model.TienSuaChua < 0)
            {
                ModelState.AddModelError(
                    nameof(model.TienSuaChua),
                    "Tiền sửa chữa không hợp lệ."
                );
            }

            var chiTietHopLe = (model.DanhSachChiTiet ?? new List<ChiTietHoaDonViewModel>())
                .Where(x => !string.IsNullOrWhiteSpace(x.TenHangHoa))
                .ToList();

            if (chiTietHopLe.Any(x =>
                x.TenHangHoa.Trim().Length > 200 ||
                x.SoLuong <= 0 ||
                x.DonGia < 0))
            {
                ModelState.AddModelError("", "Thông tin phụ tùng không hợp lệ.");
            }

            if (!ModelState.IsValid)
            {
                TempData["ThongBaoLoi"] = "Dữ liệu hóa đơn không hợp lệ. Vui lòng kiểm tra lại.";
                return RedirectToAction(nameof(LapHoaDon), new { maYC = model.MaYC });
            }

            var cuaHang = await _context.CuaHang
                .FirstOrDefaultAsync(x => x.MaCH == chuCuaHang.MaCH);

            if (cuaHang == null)
                return NotFound("Không tìm thấy cửa hàng.");

            double viDoCuaHang = Convert.ToDouble(cuaHang.ViDo);
            double kinhDoCuaHang = Convert.ToDouble(cuaHang.KinhDo);
            double viDoKhachHang = Convert.ToDouble(yeuCau.ViDo);
            double kinhDoKhachHang = Convert.ToDouble(yeuCau.KinhDo);

            if (!ToaDoHopLe(viDoCuaHang, kinhDoCuaHang) ||
                !ToaDoHopLe(viDoKhachHang, kinhDoKhachHang))
            {
                TempData["ThongBaoLoi"] = "Tọa độ cửa hàng hoặc khách hàng không hợp lệ.";
                return RedirectToAction(nameof(HoaDon));
            }

            var khoangCach = await TinhKhoangCachKm(
                kinhDoCuaHang,
                viDoCuaHang,
                kinhDoKhachHang,
                viDoKhachHang
            );

            if (khoangCach == null)
            {
                TempData["ThongBaoLoi"] = "Không thể tính khoảng cách đường bộ. Vui lòng kiểm tra tọa độ và kết nối OSRM.";
                return RedirectToAction(nameof(LapHoaDon), new { maYC = model.MaYC });
            }

            const decimal donGiaMoiKm = 15000;

            decimal phiCuuHo = khoangCach.Value * donGiaMoiKm;

            decimal tienPhuTung = chiTietHopLe.Sum(
                x => x.SoLuong * x.DonGia
            );

            var hoaDon = new HoaDon
            {
                MaYC = yeuCau.MaYC,
                MaKH = yeuCau.MaKH,
                MaCH = chuCuaHang.MaCH,
                KhoangCach = khoangCach.Value,
                DonGiaMoiKm = donGiaMoiKm,
                PhiCuuHo = phiCuuHo,
                TienSuaChua = model.TienSuaChua,
                TienPhuTung = tienPhuTung,
                ChiPhiKhac = 0,
                NgayLap = DateTime.Now,
                TrangThai = "Chờ thanh toán",
                GhiChu = model.GhiChu
            };

            foreach (var item in chiTietHopLe)
            {
                hoaDon.ChiTietHoaDons.Add(new ChiTietHoaDon
                {
                    TenHangHoa = item.TenHangHoa.Trim(),
                    SoLuong = item.SoLuong,
                    DonGia = item.DonGia
                });
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                _context.HoaDon.Add(hoaDon);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                TempData["ThongBaoLoi"] = "Không thể lưu hóa đơn. Vui lòng thử lại.";
                return RedirectToAction(nameof(LapHoaDon), new { maYC = model.MaYC });
            }

            TempData["ThongBao"] = "Đã gửi hóa đơn thành công cho khách hàng.";

            return RedirectToAction(nameof(HoaDon));
        }

        [HttpGet]
        public async Task<IActionResult> HoaDon(string? trangThai, string? tuKhoa)
        {
            var maTKClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(maTKClaim, out int maTK))
                return RedirectToAction("DangNhap", "TaiKhoan");

            var chuCuaHang = await _context.ChuCuaHang
                .FirstOrDefaultAsync(x => x.MaTK == maTK);

            if (chuCuaHang == null)
                return NotFound("Không tìm thấy thông tin chủ cửa hàng.");

            var cuaHang = await _context.CuaHang
                .FirstOrDefaultAsync(x => x.MaCH == chuCuaHang.MaCH);

            if (cuaHang == null)
                return NotFound("Không tìm thấy cửa hàng.");

            var danhSachHoaDon = await (
                from hd in _context.HoaDon
                join kh in _context.KhachHang
                    on hd.MaKH equals kh.MaKH
                join yc in _context.YeuCauCuuHo
                    on hd.MaYC equals yc.MaYC
                join pt in _context.PhuongTien
                    on yc.MaPT equals pt.MaPT
                join loai in _context.LoaiPhuongTien
                    on pt.MaLoaiPT equals loai.MaLoaiPT
                where hd.MaCH == chuCuaHang.MaCH
                select new HoaDonCuaHangItem
                {
                    MaHD = hd.MaHD,
                    MaYC = hd.MaYC,
                    MaDon = _context.DonSuaChua
                        .Where(ds => ds.MaYC == hd.MaYC)
                        .Select(ds => (int?)ds.MaDon)
                        .FirstOrDefault(),
                    TenKhachHang = kh.HoTen,
                    SoDienThoai = kh.SoDienThoai,
                    BienSo = pt.BienSo,
                    TenPhuongTien = loai.TenLoai,
                    NgayLap = hd.NgayLap,
                    PhiCuuHo = hd.PhiCuuHo,
                    TienSuaChua = hd.TienSuaChua,
                    TienPhuTung = hd.TienPhuTung,
                    TongTien = hd.TongTien,
                    TrangThai = hd.TrangThai,
                    TrangThaiSuaChua = _context.DonSuaChua
                        .Where(ds => ds.MaYC == hd.MaYC)
                        .Select(ds => ds.TrangThai)
                        .FirstOrDefault()
                }
            ).ToListAsync();

            var danhSachDonChuaCoHoaDon = await (
                from don in _context.DonSuaChua
                join kh in _context.KhachHang
                    on don.MaKH equals kh.MaKH
                join pt in _context.PhuongTien
                    on don.MaPT equals pt.MaPT
                join loai in _context.LoaiPhuongTien
                    on pt.MaLoaiPT equals loai.MaLoaiPT
                join yc in _context.YeuCauCuuHo
                    on don.MaYC equals (int?)yc.MaYC
                where don.MaCH == chuCuaHang.MaCH
                    && (don.TrangThai == "Sẵn sàng nhận" ||
                        don.TrangThai == "Đã nhận")
                    && !(_context.HoaDon.Any(hd => hd.MaYC == don.MaYC))
                select new HoaDonCuaHangItem
                {
                    MaHD = 0,
                    MaYC = don.MaYC ?? 0,
                    MaDon = don.MaDon,
                    TenKhachHang = kh.HoTen,
                    SoDienThoai = kh.SoDienThoai,
                    BienSo = pt.BienSo,
                    TenPhuongTien = loai.TenLoai,
                    NgayLap = don.NgayTiepNhan ?? DateTime.MinValue,
                    PhiCuuHo = 0,
                    TienSuaChua = don.TongTien ?? 0,
                    TienPhuTung = 0,
                    TongTien = 0,
                    TrangThai = "Chưa lập hóa đơn",
                    TrangThaiSuaChua = don.TrangThai
                }
            ).ToListAsync();

            var tatCaDon = danhSachHoaDon
                .Concat(danhSachDonChuaCoHoaDon)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(trangThai))
            {
                tatCaDon = tatCaDon.Where(x =>
                    x.TrangThai == trangThai ||
                    x.TrangThaiSuaChua == trangThai);
            }

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                tuKhoa = tuKhoa.Trim();

                tatCaDon = tatCaDon.Where(x =>
                    x.TenKhachHang.Contains(tuKhoa) ||
                    x.SoDienThoai.Contains(tuKhoa) ||
                    x.BienSo.Contains(tuKhoa) ||
                    x.MaYC.ToString().Contains(tuKhoa) ||
                    x.MaHD.ToString().Contains(tuKhoa));
            }

            var danhSach = tatCaDon
                .OrderByDescending(x => x.NgayLap)
                .ToList();

            var tatCaHoaDon = await _context.HoaDon
                .Where(x => x.MaCH == chuCuaHang.MaCH)
                .ToListAsync();

            var model = new QuanLyHoaDonViewModel
            {
                TenCuaHang = cuaHang.TenCH,
                TuKhoa = tuKhoa,
                TrangThaiFilter = trangThai,
                TongSoHoaDon = tatCaHoaDon.Count,
                SoHoaDonChoThanhToan = tatCaHoaDon.Count(x =>
                    x.TrangThai == "Chờ thanh toán"),
                TongDoanhThu = tatCaHoaDon
                    .Where(x => x.TrangThai == "Đã thanh toán")
                    .Sum(x => x.TongTien),
                DanhSachHoaDon = danhSach
            };

            return View(model);
        }

        private bool ToaDoHopLe(double viDo, double kinhDo)
        {
            return viDo >= -90 && viDo <= 90 &&
                   kinhDo >= -180 && kinhDo <= 180 &&
                   (viDo != 0 || kinhDo != 0);
        }

        private async Task<decimal?> TinhKhoangCachKm(
            double kinhDoDau,
            double viDoDau,
            double kinhDoCuoi,
            double viDoCuoi)
        {
            try
            {
                using var client = new HttpClient();

                client.Timeout = TimeSpan.FromSeconds(30);

                client.DefaultRequestHeaders.UserAgent.ParseAdd(
                    "NhaTrangRescue/1.0"
                );

                string url =
                    "https://router.project-osrm.org/route/v1/driving/" +
                    $"{kinhDoDau.ToString(CultureInfo.InvariantCulture)},{viDoDau.ToString(CultureInfo.InvariantCulture)};" +
                    $"{kinhDoCuoi.ToString(CultureInfo.InvariantCulture)},{viDoCuoi.ToString(CultureInfo.InvariantCulture)}" +
                    "?overview=false";

                var response = await client.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                    return null;

                string json = await response.Content.ReadAsStringAsync();

                using var document = JsonDocument.Parse(json);

                var root = document.RootElement;

                if (!root.TryGetProperty("code", out var code) ||
                    code.GetString() != "Ok")
                    return null;

                if (!root.TryGetProperty("routes", out var routes) ||
                    routes.GetArrayLength() == 0)
                    return null;

                double distanceMeters = routes[0]
                    .GetProperty("distance")
                    .GetDouble();

                if (distanceMeters <= 0)
                    return null;

                return Math.Round((decimal)(distanceMeters / 1000), 2);
            }
            catch
            {
                return null;
            }
        }

        public async Task<IActionResult> ThongTin()
        {
            var maTKClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(maTKClaim, out int maTK))
                return RedirectToAction("DangNhap", "TaiKhoan");

            var thongTin = await (
                from chu in _context.ChuCuaHang
                join cuaHang in _context.CuaHang
                    on chu.MaCH equals cuaHang.MaCH
                where chu.MaTK == maTK
                select cuaHang
            ).FirstOrDefaultAsync();

            if (thongTin == null)
                return NotFound("Không tìm thấy thông tin cửa hàng.");

            return View(thongTin);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhatThongTin(CuaHang model)
        {
            var maTKClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(maTKClaim, out int maTK))
                return RedirectToAction("DangNhap", "TaiKhoan");

            var chuCuaHang = await _context.ChuCuaHang
                .FirstOrDefaultAsync(x => x.MaTK == maTK);

            if (chuCuaHang == null || chuCuaHang.MaCH != model.MaCH)
                return Forbid();

            if (ModelState.IsValid)
            {
                var cuaHang = await _context.CuaHang.FindAsync(model.MaCH);

                if (cuaHang == null)
                    return NotFound();

                cuaHang.TenCH = model.TenCH;
                cuaHang.DiaChi = model.DiaChi;
                cuaHang.SoDienThoai = model.SoDienThoai;
                cuaHang.TrangThai = model.TrangThai;

                await _context.SaveChangesAsync();

                TempData["ThongBao"] = "Cập nhật thông tin cửa hàng thành công.";

                return RedirectToAction(nameof(ThongTin));
            }

            return View("ThongTin", model);
        }
    }
}
