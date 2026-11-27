
using HeThongCuuHo.Data;
using HeThongCuuHo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace HeThongCuuHo.Controllers
{
    [Authorize(Roles = "KhachHang")]
    public class PhuongTienController : Controller
    {
        private readonly DBHeThongCuuHoContext _context;

        public PhuongTienController(DBHeThongCuuHoContext context)
        {
            _context = context;
        }

        private async Task<int?> LayMaKhachHang()
        {
            var maTKClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(maTKClaim, out int maTK))
                return null;

            var khachHang = await _context.KhachHang
                .AsNoTracking()
                .FirstOrDefaultAsync(kh => kh.MaTK == maTK);

            return khachHang?.MaKH;
        }

        private async Task NapDanhSachLoaiPhuongTien(
            SuaPhuongTienViewModel model)
        {
            model.DanhSachLoaiPhuongTien = await _context.LoaiPhuongTien
                .AsNoTracking()
                .Select(x => new SelectListItem
                {
                    Value = x.MaLoaiPT.ToString(),
                    Text = x.TenLoai
                })
                .ToListAsync();
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var maKH = await LayMaKhachHang();

            if (maKH == null)
                return RedirectToAction("DangNhap", "TaiKhoan");

            var phuongTien = await _context.PhuongTien
                .AsNoTracking()
                .FirstOrDefaultAsync(pt =>
                    pt.MaPT == id &&
                    pt.MaKH == maKH.Value);

            if (phuongTien == null)
                return NotFound();

            var model = new SuaPhuongTienViewModel
            {
                MaPT = phuongTien.MaPT,
                MaLoaiPT = phuongTien.MaLoaiPT,
                BienSo = phuongTien.BienSo,
                HangXe = phuongTien.HangXe,
                DongXe = phuongTien.DongXe,
                MauSac = phuongTien.MauSac
            };

            await NapDanhSachLoaiPhuongTien(model);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(SuaPhuongTienViewModel model)
        {
            var maKH = await LayMaKhachHang();

            if (maKH == null)
                return RedirectToAction("DangNhap", "TaiKhoan");

            var phuongTien = await _context.PhuongTien
                .FirstOrDefaultAsync(pt =>
                    pt.MaPT == model.MaPT &&
                    pt.MaKH == maKH.Value);

            if (phuongTien == null)
                return NotFound();

            model.BienSo = (model.BienSo ?? "").Trim().ToUpper();
            model.HangXe = model.HangXe?.Trim();
            model.DongXe = model.DongXe?.Trim();
            model.MauSac = model.MauSac?.Trim();

            bool loaiHopLe = await _context.LoaiPhuongTien
                .AnyAsync(x => x.MaLoaiPT == model.MaLoaiPT);

            if (!loaiHopLe)
            {
                ModelState.AddModelError(
                    nameof(model.MaLoaiPT),
                    "Loại phương tiện không hợp lệ."
                );
            }

            bool trungBienSo = await _context.PhuongTien.AnyAsync(pt =>
                pt.MaKH == maKH.Value &&
                pt.MaPT != model.MaPT &&
                pt.BienSo == model.BienSo);

            if (trungBienSo)
            {
                ModelState.AddModelError(
                    nameof(model.BienSo),
                    "Biển số này đã được đăng ký."
                );
            }

            if (!ModelState.IsValid)
            {
                await NapDanhSachLoaiPhuongTien(model);
                return View(model);
            }

            phuongTien.MaLoaiPT = model.MaLoaiPT;
            phuongTien.BienSo = model.BienSo;
            phuongTien.HangXe = model.HangXe;
            phuongTien.DongXe = model.DongXe;
            phuongTien.MauSac = model.MauSac;

            await _context.SaveChangesAsync();

            TempData["ThongBao"] = "Cập nhật phương tiện thành công!";

            return RedirectToAction("Index", "KhachHang");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var maKH = await LayMaKhachHang();

            if (maKH == null)
                return RedirectToAction("DangNhap", "TaiKhoan");

            var phuongTien = await _context.PhuongTien
                .FirstOrDefaultAsync(pt =>
                    pt.MaPT == id &&
                    pt.MaKH == maKH.Value);

            if (phuongTien == null)
                return NotFound();

            bool dangCoYeuCau = await _context.YeuCauCuuHo
                .AnyAsync(yc => yc.MaPT == id);

            if (dangCoYeuCau)
            {
                TempData["Loi"] = "Không thể xóa phương tiện vì phương tiện đã có yêu cầu cứu hộ trong hệ thống.";
                return RedirectToAction("Index", "KhachHang");
            }

            _context.PhuongTien.Remove(phuongTien);

            await _context.SaveChangesAsync();

            TempData["ThongBao"] = "Xóa phương tiện thành công!";

            return RedirectToAction("Index", "KhachHang");
        }
    }
}
