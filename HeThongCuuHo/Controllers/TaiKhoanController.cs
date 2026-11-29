
using HeThongCuuHo.Data;
using HeThongCuuHo.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace HeThongCuuHo.Controllers
{
    public class TaiKhoanController : Controller
    {
        private readonly DBHeThongCuuHoContext _context;

        public TaiKhoanController(DBHeThongCuuHoContext context)
        {
            _context = context;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult DangNhap()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DangNhap(string tenDangNhap, string matKhau)
        {
            var taiKhoan = await _context.TaiKhoan
                .FirstOrDefaultAsync(x => x.TenDangNhap == tenDangNhap);

            if (taiKhoan == null ||
                taiKhoan.MatKhau != matKhau ||
                !taiKhoan.TrangThai)
            {
                ViewBag.Loi = "Tên đăng nhập hoặc mật khẩu không đúng!";
                return View();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, taiKhoan.MaTK.ToString()),
                new Claim(ClaimTypes.Name, taiKhoan.TenDangNhap),
                new Claim(ClaimTypes.Role, taiKhoan.VaiTro)
            };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal);

            switch (taiKhoan.VaiTro)
            {
                case "Admin":
                    return RedirectToAction("Index", "Admin");

                case "KhachHang":
                    return RedirectToAction("Index", "KhachHang");

                case "ChuCuaHang":
                    return RedirectToAction("Index", "QuanLyCuaHang");

                default:
                    await HttpContext.SignOutAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme);

                    return RedirectToAction("DangNhap");
            }
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DangXuat()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("DangNhap");
        }

        [AllowAnonymous]
        public IActionResult TuChoi()
        {
            return Content("Bạn không có quyền truy cập chức năng này!");
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult DangKy()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DangKy(DangKyViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            bool trungTen = await _context.TaiKhoan
                .AnyAsync(x => x.TenDangNhap == model.TenDangNhap);

            if (trungTen)
            {
                ModelState.AddModelError(
                    "TenDangNhap",
                    "Tên đăng nhập đã tồn tại!");

                return View(model);
            }

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var taiKhoan = new TaiKhoan
                {
                    TenDangNhap = model.TenDangNhap,
                    MatKhau = model.MatKhau,
                    VaiTro = "KhachHang",
                    TrangThai = true
                };

                _context.TaiKhoan.Add(taiKhoan);
                await _context.SaveChangesAsync();

                var khachHang = new KhachHang
                {
                    MaTK = taiKhoan.MaTK,
                    HoTen = model.HoTen,
                    SoDienThoai = model.SoDienThoai,
                    Email = model.Email
                };

                _context.KhachHang.Add(khachHang);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return RedirectToAction("DangNhap");
            }
            catch
            {
                await transaction.RollbackAsync();

                ModelState.AddModelError(
                    "",
                    "Đăng ký thất bại. Vui lòng thử lại!");

                return View(model);
            }
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> ThongTin()
        {
            var maTKClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(maTKClaim, out int maTK))
            {
                return RedirectToAction("DangNhap");
            }

            var taiKhoan = await _context.TaiKhoan
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.MaTK == maTK);

            if (taiKhoan == null)
            {
                await HttpContext.SignOutAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme);

                return RedirectToAction("DangNhap");
            }

            var model = new ThongTinTaiKhoanViewModel
            {
                MaTK = taiKhoan.MaTK,
                TenDangNhap = taiKhoan.TenDangNhap,
                VaiTro = taiKhoan.VaiTro,
                TrangThai = taiKhoan.TrangThai
            };

            if (taiKhoan.VaiTro == "KhachHang")
            {
                var khachHang = await _context.KhachHang
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.MaTK == maTK);

                if (khachHang != null)
                {
                    model.MaKH = khachHang.MaKH;
                    model.HoTen = khachHang.HoTen;
                    model.SoDienThoai = khachHang.SoDienThoai;
                    model.Email = khachHang.Email;
                }
            }
            else if (taiKhoan.VaiTro == "ChuCuaHang")
            {
                var thongTinCuaHang = await (
                    from chu in _context.ChuCuaHang
                    join ch in _context.CuaHang
                        on chu.MaCH equals ch.MaCH
                    where chu.MaTK == maTK
                    select new
                    {
                        ch.MaCH,
                        ch.TenCH,
                        ch.DiaChi,
                        ch.SoDienThoai
                    }
                ).FirstOrDefaultAsync();

                if (thongTinCuaHang != null)
                {
                    model.MaCH = thongTinCuaHang.MaCH;
                    model.TenCH = thongTinCuaHang.TenCH;
                    model.DiaChi = thongTinCuaHang.DiaChi;
                    model.SoDienThoai = thongTinCuaHang.SoDienThoai;
                }
            }

            return View(model);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ThongTin(ThongTinTaiKhoanViewModel model)
        {
            var maTKClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(maTKClaim, out int maTK))
            {
                return RedirectToAction("DangNhap");
            }

            var taiKhoan = await _context.TaiKhoan
                .FirstOrDefaultAsync(x => x.MaTK == maTK);

            if (taiKhoan == null)
            {
                return RedirectToAction("DangNhap");
            }

            if (taiKhoan.VaiTro == "KhachHang")
            {
                var khachHang = await _context.KhachHang
                    .FirstOrDefaultAsync(x => x.MaTK == maTK);

                if (khachHang == null)
                {
                    return NotFound("Không tìm thấy thông tin khách hàng.");
                }

                if (string.IsNullOrWhiteSpace(model.HoTen))
                {
                    ModelState.AddModelError(
                        "HoTen",
                        "Vui lòng nhập họ và tên.");
                }

                if (!ModelState.IsValid)
                {
                    model.MaTK = taiKhoan.MaTK;
                    model.TenDangNhap = taiKhoan.TenDangNhap;
                    model.VaiTro = taiKhoan.VaiTro;
                    model.TrangThai = taiKhoan.TrangThai;

                    return View(model);
                }

                khachHang.HoTen = model.HoTen!.Trim();
                khachHang.SoDienThoai = model.SoDienThoai?.Trim();
                khachHang.Email = model.Email?.Trim();
            }
            else if (taiKhoan.VaiTro == "ChuCuaHang")
            {
                var chuCuaHang = await _context.ChuCuaHang
                    .FirstOrDefaultAsync(x => x.MaTK == maTK);

                if (chuCuaHang == null)
                {
                    return NotFound("Không tìm thấy thông tin chủ cửa hàng.");
                }

                var cuaHang = await _context.CuaHang
                    .FirstOrDefaultAsync(x => x.MaCH == chuCuaHang.MaCH);

                if (cuaHang == null)
                {
                    return NotFound("Không tìm thấy cửa hàng.");
                }

                if (string.IsNullOrWhiteSpace(model.TenCH))
                {
                    ModelState.AddModelError(
                        "TenCH",
                        "Vui lòng nhập tên cửa hàng.");
                }

                if (string.IsNullOrWhiteSpace(model.DiaChi))
                {
                    ModelState.AddModelError(
                        "DiaChi",
                        "Vui lòng nhập địa chỉ cửa hàng.");
                }

                if (!ModelState.IsValid)
                {
                    model.MaTK = taiKhoan.MaTK;
                    model.TenDangNhap = taiKhoan.TenDangNhap;
                    model.VaiTro = taiKhoan.VaiTro;
                    model.TrangThai = taiKhoan.TrangThai;

                    return View(model);
                }

                cuaHang.TenCH = model.TenCH!.Trim();
                cuaHang.DiaChi = model.DiaChi!.Trim();
                cuaHang.SoDienThoai = model.SoDienThoai?.Trim();
            }
            else if (taiKhoan.VaiTro == "Admin")
            {
                return RedirectToAction("ThongTin");
            }
            else
            {
                return Forbid();
            }

            await _context.SaveChangesAsync();

            TempData["ThongBao"] = "Cập nhật thông tin thành công!";

            return RedirectToAction("ThongTin");
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DoiMatKhau(DoiMatKhauViewModel model)
        {
            var maTKClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(maTKClaim, out int maTK))
            {
                return RedirectToAction("DangNhap");
            }

            var taiKhoan = await _context.TaiKhoan
                .FirstOrDefaultAsync(x => x.MaTK == maTK);

            if (taiKhoan == null)
            {
                return RedirectToAction("DangNhap");
            }

            if (!ModelState.IsValid)
            {
                TempData["Loi"] = ModelState.Values
                    .SelectMany(x => x.Errors)
                    .Select(x => x.ErrorMessage)
                    .FirstOrDefault() ?? "Thông tin đổi mật khẩu không hợp lệ.";

                return RedirectToAction("ThongTin");
            }

            if (taiKhoan.MatKhau != model.MatKhauHienTai)
            {
                TempData["Loi"] = "Mật khẩu hiện tại không chính xác.";
                return RedirectToAction("ThongTin");
            }

            if (model.MatKhauHienTai == model.MatKhauMoi)
            {
                TempData["Loi"] = "Mật khẩu mới phải khác mật khẩu hiện tại.";
                return RedirectToAction("ThongTin");
            }

            taiKhoan.MatKhau = model.MatKhauMoi;

            await _context.SaveChangesAsync();

            TempData["ThongBao"] = "Đổi mật khẩu thành công!";

            return RedirectToAction("ThongTin");
        }

    }
}
