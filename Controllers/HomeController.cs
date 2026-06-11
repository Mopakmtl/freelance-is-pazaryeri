using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FreelanceIsPazaryeri.Data;

namespace FreelanceIsPazaryeri.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;

        public HomeController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index(string search, string kategori)
        {
            var ilanlar = _db.Ilanlar
                .Include(i => i.Kullanici)
                .Where(i => i.YayindaMi)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
                ilanlar = ilanlar.Where(i => i.Baslik.Contains(search) || i.Aciklama.Contains(search));

            if (!string.IsNullOrEmpty(kategori))
                ilanlar = ilanlar.Where(i => i.Kategori == kategori);

            ViewBag.Search = search;
            ViewBag.Kategori = kategori;
            ViewBag.Kategoriler = await _db.Ilanlar
                .Where(i => i.YayindaMi)
                .Select(i => i.Kategori)
                .Distinct()
                .ToListAsync();

            return View(await ilanlar.OrderByDescending(i => i.Id).ToListAsync());
        }
    }
}
