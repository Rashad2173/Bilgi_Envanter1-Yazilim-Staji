using Bilgi_Envanter1.Data;
using Bilgi_Envanter1.Filters;
using Bilgi_Envanter1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace Bilgi_Envanter1.Controllers
{
    [AdminAuthFilter]
    public class OemController : Controller
    {
        private readonly ApplicationDbContext _ctx;
        public OemController(ApplicationDbContext ctx) => _ctx = ctx;

        /* ---------- L İ S T E ---------- */
        public IActionResult Index(string q)
        {
            var oemler = _ctx.Oemler
                             .Include(o => o.Urun)
                             .AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.ToLower();
                oemler = oemler.Where(o =>
                    o.Isim.ToLower().Contains(q) ||
                    (o.SeriNo ?? "").ToLower().Contains(q) ||
                    (o.Urun != null && o.Urun.UrunAdi.ToLower().Contains(q)));
            }

            return View(oemler.OrderBy(o => o.Isim).ToList());
        }

        /* ---------- E K L E (GET) ---------- */
        [HttpGet]
        public IActionResult Ekle()
        {
            ViewBag.Urunler = _ctx.Urunler.ToList();
            return View();
        }

        /* ---------- E K L E (POST) ---------- */
        [HttpPost]
        public IActionResult Ekle(Oem oem)
        {
            ModelState.Remove(nameof(Oem.SeriNo));
            if (!ModelState.IsValid)
            {
                ViewBag.Urunler = _ctx.Urunler.ToList();
                return View(oem);
            }

            _ctx.Oemler.Add(oem);
            _ctx.SaveChanges();

            // LOG EKLE
            _ctx.OemLoglari.Add(new OemLog
            {
                OemID = oem.ID,
                UrunID = oem.UrunID,
                YapilanIslem = "Eklendi",
                Admin = HttpContext.Session.GetString("admin") ?? "Bilinmiyor",
                Tarih = DateTime.Now
            });
            _ctx.SaveChanges();

            return RedirectToAction("Index");
        }

        /* ---------- D Ü Z E N L E (GET) ---------- */
        [HttpGet]
        public IActionResult Duzenle(int id)
        {
            var oem = _ctx.Oemler.Find(id);
            if (oem == null) return NotFound();

            ViewBag.Urunler = _ctx.Urunler.ToList();
            return View(oem);
        }

        /* ---------- D Ü Z E N L E (POST) ---------- */
        [HttpPost]
        public IActionResult Duzenle(Oem oem)
        {
            ModelState.Remove(nameof(Oem.SeriNo));
            if (!ModelState.IsValid)
            {
                ViewBag.Urunler = _ctx.Urunler.ToList();
                return View(oem);
            }

            _ctx.Oemler.Update(oem);
            _ctx.SaveChanges();

            // LOG EKLE
            _ctx.OemLoglari.Add(new OemLog
            {
                OemID = oem.ID,
                UrunID = oem.UrunID,
                YapilanIslem = "Güncellendi",
                Admin = HttpContext.Session.GetString("admin") ?? "Bilinmiyor",
                Tarih = DateTime.Now
            });
            _ctx.SaveChanges();

            return RedirectToAction("Index");
        }

        /* ---------- A Y I R (OEM'i üründen ayır) ---------- */
        [HttpPost]
        public IActionResult Ayir(int id)
        {
            var oem = _ctx.Oemler.Find(id);
            if (oem == null) return NotFound();

            var eskiUrunId = oem.UrunID;
            oem.UrunID = null;
            _ctx.SaveChanges();

            // LOG EKLE
            _ctx.OemLoglari.Add(new OemLog
            {
                OemID = oem.ID,
                UrunID = eskiUrunId,
                YapilanIslem = "Üründen Ayrıldı",
                Admin = HttpContext.Session.GetString("admin") ?? "Bilinmiyor",
                Tarih = DateTime.Now
            });
            _ctx.SaveChanges();

            return RedirectToAction("Index");
        }

        /* ---------- CSV EXPORT ---------- */
        public IActionResult ExportCsv()
        {
            var list = _ctx.Oemler.Include(o => o.Urun).ToList();

            var sb = new StringBuilder();
            sb.AppendLine("ID,İsim,Seri No,Bağlı Ürün");

            foreach (var o in list)
            {
                var urunAdi = o.Urun?.UrunAdi ?? "Boşta";
                sb.AppendLine($"{o.ID},{o.Isim},{o.SeriNo},{urunAdi}");
            }

            var bom = new byte[] { 0xEF, 0xBB, 0xBF };
            var bytes = bom.Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();

            return File(bytes, "text/csv", "oem_listesi.csv");
        }
        public IActionResult Loglar(int? oemId)
        {
            var loglar = _ctx.OemLoglari
                .Include(l => l.Oem)
                .Include(l => l.Urun)
                .AsQueryable();

            if (oemId != null)
            {
                ViewBag.FiltrelenenOemId = oemId;
                loglar = loglar.Where(l => l.OemID == oemId);
            }

            return View(loglar.OrderByDescending(l => l.Tarih).ToList());
        }
        public IActionResult ExportCsvLoglar()
        {
            var logs = _ctx.OemLoglari
                .Include(l => l.Oem)
                .Include(l => l.Urun)
                .OrderByDescending(l => l.Tarih)
                .ToList();

            var sb = new StringBuilder();
            sb.AppendLine("ID,OEM,Seri No,Bağlı Ürün,Yapılan İşlem,Admin,Tarih");

            foreach (var log in logs)
            {
                var oemIsim = log.Oem?.Isim ?? "Yok";
                var seriNo = log.Oem?.SeriNo ?? "Yok";
                var urunAdi = log.Urun?.UrunAdi ?? "Boşta";
                var tarih = log.Tarih.ToString("dd.MM.yyyy HH:mm");

                sb.AppendLine($"{log.ID},{oemIsim},{seriNo},{urunAdi},{log.YapilanIslem},{log.Admin},{tarih}");
            }

            var bom = new byte[] { 0xEF, 0xBB, 0xBF };
            var bytes = bom.Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
            return File(bytes, "text/csv", "oem_islem_loglari.csv");
        }
        [HttpGet]
        public IActionResult Ata(int id)
        {
            var oem = _ctx.Oemler.FirstOrDefault(o => o.ID == id);
            if (oem == null) return NotFound();

            ViewBag.Urunler = _ctx.Urunler.ToList();
            return View(oem);
        }
        [HttpPost]
        public IActionResult Ata(Oem oem)
        {
            var existingOem = _ctx.Oemler.Find(oem.ID);
            if (existingOem == null) return NotFound();

            existingOem.UrunID = oem.UrunID;

            _ctx.OemLoglari.Add(new OemLog
            {
                OemID = existingOem.ID,
                UrunID = oem.UrunID,
                YapilanIslem = "Ürüne Atandı",
                Admin = HttpContext.Session.GetString("admin") ?? "Bilinmiyor",
                Tarih = DateTime.Now
            });

            _ctx.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
