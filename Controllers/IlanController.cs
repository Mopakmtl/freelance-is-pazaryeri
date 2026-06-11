using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FreelanceIsPazaryeri.Data;
using FreelanceIsPazaryeri.Models;

namespace FreelanceIsPazaryeri.Controllers
{
    public class IlanController : Controller
    {
        private readonly AppDbContext _db;

        public IlanController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
            if (kullaniciId == null)
                return RedirectToAction("Login", "Kullanici");

            var ilanlar = await _db.Ilanlar
                .Where(i => i.KullaniciId == kullaniciId.Value)
                .OrderByDescending(i => i.Id)
                .ToListAsync();
            return View(ilanlar);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(Ilan ilan)
        {
            var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
            if (kullaniciId == null)
                return RedirectToAction("Login", "Kullanici");

            if (ModelState.IsValid)
            {
                ilan.KullaniciId = kullaniciId.Value;
                _db.Ilanlar.Add(ilan);
                await _db.SaveChangesAsync();
                TempData["Success"] = "İlan yayınlandı.";
                return RedirectToAction("Index");
            }
            return View(ilan);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var ilan = await _db.Ilanlar.FindAsync(id);
            if (ilan == null) return NotFound();
            var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
            if (ilan.KullaniciId != kullaniciId) return Unauthorized();
            return View(ilan);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Ilan ilan)
        {
            if (ModelState.IsValid)
            {
                _db.Ilanlar.Update(ilan);
                await _db.SaveChangesAsync();
                TempData["Success"] = "İlan güncellendi.";
                return RedirectToAction("Index");
            }
            return View(ilan);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var ilan = await _db.Ilanlar.FindAsync(id);
            if (ilan == null) return NotFound();
            return View(ilan);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ilan = await _db.Ilanlar.FindAsync(id);
            if (ilan != null)
            {
                _db.Ilanlar.Remove(ilan);
                await _db.SaveChangesAsync();
                TempData["Success"] = "İlan silindi.";
            }
            return RedirectToAction("Index");
        }
    }
}
