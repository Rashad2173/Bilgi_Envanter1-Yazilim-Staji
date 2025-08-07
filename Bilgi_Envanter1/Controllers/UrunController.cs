using Bilgi_Envanter1.Data;
using Bilgi_Envanter1.Filters;
using Bilgi_Envanter1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Text;

namespace Bilgi_Envanter1.Controllers
{
    [AdminAuthFilter]
    public class UrunController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UrunController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string search)
        {
            var urunler = _context.Urunler
                .Where(u => u.CalisiyorMu) // Sadece çalışan ürünleri göster
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                urunler = urunler.Where(u =>
                    u.UrunAdi.Contains(search) ||
                    u.SeriNo.Contains(search));
            }

            return View(urunler.ToList());
        }

        [HttpGet]
        public IActionResult Ekle()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Ekle(Urun urun)
        {
            /* 1) Admin’i önce ata  */
            var adminName = HttpContext.Session.GetString("admin") ?? "Bilinmiyor";
            urun.EkleyenAdmin = adminName;

            /* 2) ModelState’ten eski hatayı çıkar  */
            ModelState.Remove(nameof(Urun.EkleyenAdmin));

            /* 3) Şimdi doğrula  */
            if (!ModelState.IsValid)
                return View(urun);

            /* 4) Diğer varsayılan alanlar */
            urun.CalisiyorMu = true;
            urun.BostaMi = true;
            urun.ServiseGidisSayisi = 0;
            urun.EklenmeTarihi = DateTime.Now;
            urun.AtamaSayisi = 0;
            urun.UrunDurumu = "Çalışıyor";

            _context.Urunler.Add(urun);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }


        [HttpGet]
        public IActionResult Duzenle(int id)
        {
            var urun = _context.Urunler.Find(id);
            if (urun == null) return NotFound();
            return View(urun);
        }

        [HttpPost]
        public IActionResult Duzenle(Urun urun)
        {
            if (ModelState.IsValid)
            {
                // Veritabanından mevcut ürünü çekiyoruz
                var mevcutUrun = _context.Urunler.AsNoTracking().FirstOrDefault(u => u.ID == urun.ID);
                if (mevcutUrun == null) return NotFound();

                // UrunDurumu'na göre CalisiyorMu ayarı
                if (urun.UrunDurumu == "Kullanım Dışı")
                {
                    urun.CalisiyorMu = false;
                }
                else
                {
                    urun.CalisiyorMu = true;
                }

                // Eğer durum "Serviste"ye geçtiyse ve daha önce farklıysa +1 artır
                if (mevcutUrun.UrunDurumu != "Serviste" && urun.UrunDurumu == "Serviste")
                {
                    urun.ServiseGidisSayisi += 1;
                }

                _context.Urunler.Update(urun);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(urun);
        }
        public IActionResult Detay(int id)
        {
            var urun = _context.Urunler.FirstOrDefault(u => u.ID == id);
            if (urun == null) return NotFound();

            // En son kime atandığı (Aktif olan Depo kaydı)
            var zimmet = _context.Depolar
                .Include(d => d.Kisi)
                .FirstOrDefault(d => d.UrunID == id && d.Aktivmi);

            ViewBag.KimeAtandi = zimmet?.Kisi?.Ad ?? "Kimseye atanmadı";

            return View(urun);
        }

        [HttpPost]
        public IActionResult ArizaliYap(int id, string arizaSebebi)
        {
            var urun = _context.Urunler.FirstOrDefault(u => u.ID == id);
            if (urun == null)
                return NotFound();

            urun.UrunDurumu = "Kullanım Dışı"; // ✅ Bu otomatik olarak CalisiyorMu = false yapar
            urun.ArizaSebebi = arizaSebebi;

            _context.SaveChanges();
            return RedirectToAction("Index");
        }


        public IActionResult Arizalilar()
        {
            var arizaliUrunler = _context.Urunler
                .Where(u => !u.CalisiyorMu)
                .ToList();

            var adminName = HttpContext.Session.GetString("admin");
            var admin = _context.Adminler.FirstOrDefault(a => a.Name == adminName);
            ViewBag.AdminId = admin?.ID ?? 0;

            return View(arizaliUrunler);
        }

        [HttpPost]
        public IActionResult ArizaliGeriAl(int id)
        {
            var urun = _context.Urunler.FirstOrDefault(u => u.ID == id);
            if (urun == null)
            {
                return NotFound();
            }

            // Ürünü çalışır hale getir
            urun.CalisiyorMu = true;
            urun.UrunDurumu = "Çalışıyor";

            // Gerekirse diğer logik işlemleri de buraya ekleyebilirsin

            _context.SaveChanges();

            return RedirectToAction("Arizalilar");
        }
        [HttpGet]
        [HttpGet]
        public IActionResult ExportCsv()
        {
            var aktifZimmetler = _context.Depolar
                .Include(d => d.Kisi)
                .Where(d => d.Aktivmi)
                .ToList();

            var urunler = _context.Urunler
                .Where(u => u.CalisiyorMu)
                .ToList();

            var csv = new StringBuilder();
            csv.AppendLine("ID,Ürün Adı,Seri No,Durumu,Çalışıyor mu?,Boşta mı?,Servise Gidiş,Eklenme Tarihi,Ekleyen Admin,Atama Sayısı,Kime Atandı");

            foreach (var u in urunler)
            {
                var zimmet = aktifZimmetler.FirstOrDefault(z => z.UrunID == u.ID);
                var kimeAtandi = zimmet?.Kisi?.Ad ?? "Kimseye atanmadı";

                csv.AppendLine($"{u.ID},{u.UrunAdi},{u.SeriNo},{u.UrunDurumu},{(u.CalisiyorMu ? "Evet" : "Hayır")},{(u.BostaMi ? "Evet" : "Hayır")},{u.ServiseGidisSayisi},{u.EklenmeTarihi:yyyy-MM-dd HH:mm},{u.EkleyenAdmin},{u.AtamaSayisi},{kimeAtandi}");
            }

            var bom = new byte[] { 0xEF, 0xBB, 0xBF };
            var contentBytes = Encoding.UTF8.GetBytes(csv.ToString());
            var finalBytes = bom.Concat(contentBytes).ToArray();

            return File(finalBytes, "text/csv", "urunler.csv");
        }
        public IActionResult ExportCsvArizalilar()
        {
            var arizaliUrunler = _context.Urunler
                .Where(u => !u.CalisiyorMu)
                .Select(u => new
                {
                    u.ID,
                    u.UrunAdi,
                    u.SeriNo,
                    u.UrunDurumu,
                    CalisiyorMu = u.CalisiyorMu ? "Evet" : "Hayır",
                    BostaMi = u.BostaMi ? "Evet" : "Hayır",
                    u.ServiseGidisSayisi,
                    EklenmeTarihi = u.EklenmeTarihi.ToString("yyyy-MM-dd HH:mm"),
                    u.EkleyenAdmin,
                    u.AtamaSayisi
                })
                .ToList();

            var csv = new System.Text.StringBuilder();
            csv.AppendLine("ID,Ürün Adı,Seri No,Durumu,Çalışıyor mu?,Boşta mı?,Servise Gidiş,Eklenme Tarihi,Ekleyen Admin,Atama Sayısı");

            foreach (var u in arizaliUrunler)
            {
                csv.AppendLine($"{u.ID},{u.UrunAdi},{u.SeriNo},{u.UrunDurumu},{u.CalisiyorMu},{u.BostaMi},{u.ServiseGidisSayisi},{u.EklenmeTarihi},{u.EkleyenAdmin},{u.AtamaSayisi}");
            }

            var bom = new byte[] { 0xEF, 0xBB, 0xBF };
            var contentBytes = System.Text.Encoding.UTF8.GetBytes(csv.ToString());
            var finalBytes = bom.Concat(contentBytes).ToArray();

            return File(finalBytes, "text/csv", "arizali_urunler.csv");
        }
        public IActionResult Bilesenler(int urunId)
        {
            var urun = _context.Urunler
                               .Include(u => u.Oemler)
                               .FirstOrDefault(u => u.ID == urunId);
            if (urun == null) return NotFound();
            return View(urun);          //  Views/Urun/Bilesenler.cshtml
        }

    }
}