using Bilgi_Envanter1.Data;
using Bilgi_Envanter1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Bilgi_Envanter1.Controllers
{
    public class KisiController : Controller
    {
        private readonly ApplicationDbContext _context;

        public KisiController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var kisiler = _context.Kisiler
                .Include(k => k.Birim)
                .Include(k => k.Konum)
                .ToList();

            return View(kisiler);
        }

        [HttpGet]
        public IActionResult Ekle()
        {
            ViewBag.Konumlar = new SelectList(_context.Konumlar.ToList(), "ID", "KonumAdi");
            ViewBag.Birimler = new SelectList(Enumerable.Empty<Birim>(), "ID", "BirimAdi"); // Başlangıçta boş
            return View();
        }

        [HttpPost]
        public IActionResult Ekle(Kisi kisi)
        {
            // Birim ve Konum ilişkisi doğrulama
            var dogruBirimMi = _context.Birimler.Any(b => b.ID == kisi.BirimID && b.KonumID == kisi.KonumID);

            if (!dogruBirimMi)
            {
                ModelState.AddModelError("BirimID", "Seçilen birim, seçilen konuma ait değildir.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Konumlar = new SelectList(_context.Konumlar.ToList(), "ID", "KonumAdi", kisi.KonumID);
                ViewBag.Birimler = new SelectList(
                    _context.Birimler.Where(b => b.KonumID == kisi.KonumID).ToList(),
                    "ID", "BirimAdi", kisi.BirimID);
                return View(kisi);
            }

            _context.Kisiler.Add(kisi);
            _context.SaveChanges();

            return RedirectToAction("Index", "Kisi");
        }

        // Dinamik olarak konuma göre birimler döner
        [HttpGet]
        public IActionResult BirimleriGetir(int konumId)
        {
            var birimler = _context.Birimler
                .Where(b => b.KonumID == konumId)
                .Select(b => new { b.ID, b.BirimAdi })
                .ToList();

            return Json(birimler);
        }
        [HttpGet]
        public IActionResult Duzenle(int id)
        {
            var kisi = _context.Kisiler.FirstOrDefault(k => k.ID == id);
            if (kisi == null) return NotFound();

            ViewBag.Konumlar = new SelectList(_context.Konumlar.ToList(), "ID", "KonumAdi", kisi.KonumID);
            ViewBag.Birimler = new SelectList(_context.Birimler.Where(b => b.KonumID == kisi.KonumID).ToList(), "ID", "BirimAdi", kisi.BirimID);

            return View(kisi);
        }
        [HttpPost]
        public IActionResult Duzenle(Kisi kisi)
        {
            var dogruBirimMi = _context.Birimler.Any(b => b.ID == kisi.BirimID && b.KonumID == kisi.KonumID);

            if (!dogruBirimMi)
            {
                ModelState.AddModelError("BirimID", "Seçilen birim, seçilen konuma ait değildir.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Konumlar = new SelectList(_context.Konumlar.ToList(), "ID", "KonumAdi", kisi.KonumID);
                ViewBag.Birimler = new SelectList(_context.Birimler.Where(b => b.KonumID == kisi.KonumID).ToList(), "ID", "BirimAdi", kisi.BirimID);
                return View(kisi);
            }

            _context.Kisiler.Update(kisi);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult ExportCsv()
        {
            var data = _context.Kisiler
                .Include(x => x.Birim)
                .Include(x => x.Konum)
                .Select(x => new
                {
                    x.ID,
                    x.Ad,
                    BirimAdi = x.Birim.BirimAdi,
                    KonumAdi = x.Konum.KonumAdi,
                    x.Aktivmi
                })
                .ToList();

            var csv = new System.Text.StringBuilder();
            csv.AppendLine("ID,Ad,Birim Adı,Konum Adı,Aktif mi");

            foreach (var x in data)
            {
                string aktifDurum = x.Aktivmi ? "Evet" : "Hayır";
                csv.AppendLine($"{x.ID},{x.Ad},{x.BirimAdi},{x.KonumAdi},{aktifDurum}");
            }

            var bom = new byte[] { 0xEF, 0xBB, 0xBF };
            var contentBytes = System.Text.Encoding.UTF8.GetBytes(csv.ToString());
            var finalBytes = bom.Concat(contentBytes).ToArray();
            return File(finalBytes, "text/csv", "kisiler.csv");
        }

    }
}
