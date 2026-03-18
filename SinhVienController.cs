using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLSV.Data;
using QLSV.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Hosting;
namespace QLSV.Controllers
{
    public class SinhVienController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public SinhVienController(ApplicationDbContext context,
                          IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // ===================== INDEX =====================
        public async Task<IActionResult> Index()
        {
            var sinhviens = await _context.SinhVien
                                .Include(s => s.NganhHoc)
                                .ToListAsync();

            return View(sinhviens);
        }

        // ===================== DETAILS =====================
        public async Task<IActionResult> Details(string id)
        {
            if (id == null) return NotFound();

            var sinhvien = await _context.SinhVien
                .Include(s => s.NganhHoc)
                .FirstOrDefaultAsync(m => m.MaSV == id);

            if (sinhvien == null) return NotFound();

            return View(sinhvien);
        }

        // ===================== CREATE =====================
        public IActionResult Create()
        {
            ViewBag.MaNganh =
                new SelectList(_context.NganhHoc, "MaNganh", "TenNganh");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SinhVien sinhvien, IFormFile HinhFile)
        {
            if (ModelState.IsValid)
            {
                if (HinhFile != null)
                {
                    string folder = Path.Combine(_webHostEnvironment.WebRootPath, "images");

                    if (!Directory.Exists(folder))
                    {
                        Directory.CreateDirectory(folder);
                    }

                    string fileName = Guid.NewGuid().ToString() + "_" + HinhFile.FileName;

                    string filePath = Path.Combine(folder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await HinhFile.CopyToAsync(stream);
                    }

                    sinhvien.Hinh = "/images/" + fileName;
                }

                _context.Add(sinhvien);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.MaNganh =
                new SelectList(_context.NganhHoc, "MaNganh", "TenNganh", sinhvien.MaNganh);

            return View(sinhvien);
        }
        // ===================== EDIT =====================
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null) return NotFound();

            var sinhvien = await _context.SinhVien.FindAsync(id);
            if (sinhvien == null) return NotFound();

            ViewBag.MaNganh =
                new SelectList(_context.NganhHoc, "MaNganh", "TenNganh", sinhvien.MaNganh);

            return View(sinhvien);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, SinhVien sinhvien)
        {
            if (id != sinhvien.MaSV) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(sinhvien);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.MaNganh =
                new SelectList(_context.NganhHoc, "MaNganh", "TenNganh", sinhvien.MaNganh);

            return View(sinhvien);
        }

        // ===================== DELETE =====================
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null) return NotFound();

            var sinhvien = await _context.SinhVien
                .Include(s => s.NganhHoc)
                .FirstOrDefaultAsync(m => m.MaSV == id);

            if (sinhvien == null) return NotFound();

            return View(sinhvien);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var sinhvien = await _context.SinhVien.FindAsync(id);

            if (sinhvien != null)
            {
                _context.SinhVien.Remove(sinhvien);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}