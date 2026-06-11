using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FreelanceIsPazaryeri.Data;
using FreelanceIsPazaryeri.Models;

namespace FreelanceIsPazaryeri.Controllers
{
    public class SiparisController : Controller
    {
        private readonly AppDbContext _db;

        public SiparisController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
            if (kullaniciId == null)
                return RedirectToAction("Login", "Kullanici");

            var rol = HttpContext.Session.GetString("KullaniciRol");
            List<Siparis> siparisler;
            if (rol == "Yazilimci")
            {
                siparisler = await _db.Siparisler
                    .Include(s => s.Ilan)
                    .Include(s => s.Musteri)
                    .Where(s => s.Ilan!.KullaniciId == kullaniciId.Value)
                    .OrderByDescending(s => s.SiparisTarihi)
                    .ToListAsync();
            }
            else
            {
                siparisler = await _db.Siparisler
                    .Include(s => s.Ilan)
                    .ThenInclude(i => i!.Kullanici)
                    .Where(s => s.MusteriId == kullaniciId.Value)
                    .OrderByDescending(s => s.SiparisTarihi)
                    .ToListAsync();
            }
            return View(siparisler);
        }

        public async Task<IActionResult> SatinAl(int ilanId)
        {
            var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
            if (kullaniciId == null)
                return RedirectToAction("Login", "Kullanici");

            var ilan = await _db.Ilanlar.Include(i => i.Kullanici).FirstOrDefaultAsync(i => i.Id == ilanId);
            if (ilan == null || !ilan.YayindaMi)
            {
                TempData["Error"] = "İlan bulunamadı.";
                return RedirectToAction("Index", "Home");
            }

            var musteri = await _db.Kullanicilar.FindAsync(kullaniciId.Value);
            if (musteri!.Bakiye < ilan.Fiyat)
            {
                TempData["WarningSwal"] = "Yetersiz bakiye! Lütfen hesabınıza para yükleyin.";
                return RedirectToAction("Index", "Home");
            }

            var siparis = new Siparis
            {
                IlanId = ilanId,
                MusteriId = kullaniciId.Value,
                SiparisTarihi = DateTime.Now,
                Durum = "Beklemede"
            };
            _db.Siparisler.Add(siparis);
            await _db.SaveChangesAsync();

            TempData["Success"] = "Sipariş oluşturuldu.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> SiparisiTamamla(int id)
        {
            var siparis = await _db.Siparisler
                .Include(s => s.Ilan)
                .ThenInclude(i => i!.Kullanici)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (siparis == null) return NotFound();

            using var transaction = await _db.Database.BeginTransactionAsync();
            try
            {
                var musteri = await _db.Kullanicilar.FindAsync(siparis.MusteriId);
                var freelancer = await _db.Kullanicilar.FindAsync(siparis.Ilan!.KullaniciId);

                musteri!.Bakiye -= siparis.Ilan.Fiyat;
                freelancer!.Bakiye += siparis.Ilan.Fiyat;

                siparis.Durum = "Tamamlandi";
                await _db.SaveChangesAsync();
                await transaction.CommitAsync();

                TempData["Success"] = "Sipariş tamamlandı. Ödeme freelancer hesabına aktarıldı.";
            }
            catch
            {
                await transaction.RollbackAsync();
                TempData["Error"] = "İşlem sırasında hata oluştu.";
            }
            return RedirectToAction("Index");
        }
    }
}
