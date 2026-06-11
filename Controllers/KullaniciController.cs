using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FreelanceIsPazaryeri.Data;
using FreelanceIsPazaryeri.Models;

namespace FreelanceIsPazaryeri.Controllers
{
    public class KullaniciController : Controller
    {
        private readonly AppDbContext _db;

        public KullaniciController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult Register() => View();

        [HttpPost]
        public async Task<IActionResult> Register(Kullanici kullanici)
        {
            if (ModelState.IsValid)
            {
                if (await _db.Kullanicilar.AnyAsync(k => k.Email == kullanici.Email))
                {
                    ModelState.AddModelError("Email", "Bu email zaten kayıtlı.");
                    return View(kullanici);
                }
                _db.Kullanicilar.Add(kullanici);
                await _db.SaveChangesAsync();
                HttpContext.Session.SetInt32("KullaniciId", kullanici.Id);
                HttpContext.Session.SetString("KullaniciAdi", kullanici.AdSoyad);
                HttpContext.Session.SetString("KullaniciRol", kullanici.Rol);
                TempData["Success"] = "Kayıt başarılı!";
                return RedirectToAction("Index", "Home");
            }
            return View(kullanici);
        }

        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(string email, string sifre)
        {
            var kullanici = await _db.Kullanicilar
                .FirstOrDefaultAsync(k => k.Email == email && k.Sifre == sifre);
            if (kullanici == null)
            {
                ModelState.AddModelError("", "Email veya şifre hatalı.");
                return View();
            }
            HttpContext.Session.SetInt32("KullaniciId", kullanici.Id);
            HttpContext.Session.SetString("KullaniciAdi", kullanici.AdSoyad);
            HttpContext.Session.SetString("KullaniciRol", kullanici.Rol);
            TempData["Success"] = "Giriş başarılı!";
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}
