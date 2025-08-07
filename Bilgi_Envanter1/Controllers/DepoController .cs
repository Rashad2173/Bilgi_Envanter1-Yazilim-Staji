using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Bilgi_Envanter1.Data;
using Bilgi_Envanter1.Filters;
using Bilgi_Envanter1.Models;

namespace Bilgi_Envanter1.Controllers
{
    [AdminAuthFilter]
    public class DepoController : Controller
    {
        private readonly ApplicationDbContext _context;
        public DepoController(ApplicationDbContext context) => _context = context;

        /* ---------- AKTİF KAYIT ---------- */
        public IActionResult Index(int? urunId)
        {
            var zimmetliler = _context.Depolar
                .Include(d => d.Urun)
                .Include(d => d.Kisi).ThenInclude(k => k.Birim)
                .Include(d => d.Kisi).ThenInclude(k => k.Konum)
                .Include(d => d.OncekiKisi)
                .Where(d => d.Aktivmi);

            var bostaUrunler = _context.Urunler
                .Where(u => u.BostaMi)
                .Select(u => new Depo
                {
                    Urun = u,
                    SeriNo = u.SeriNo,
                    Aktivmi = false, // bu sayede view'da ayıracağız
                    Kisi = null,
                    OncekiKisi = null,
                    Tarih = null
                });

            var combined = zimmetliler.ToList();
            combined.AddRange(bostaUrunler.ToList());

            if (urunId != null)
            {
                combined = combined.Where(d => d.Urun.ID == urunId).ToList();
                ViewBag.FiltreUrunAdi = _context.Urunler.Find(urunId)?.UrunAdi;
            }

            return View(combined.OrderByDescending(d => d.Tarih ?? DateTime.MinValue).ToList());

        }


        /* ---------- VER (GET) ---------- */
        [HttpGet]
        public IActionResult Ver()
        {
            ViewBag.Urunler = _context.Urunler
                .Where(u => u.CalisiyorMu)                 // ← eklendi
                .ToList();

            ViewBag.Kisiler = _context.Kisiler
                .Include(k => k.Birim)
                .Include(k => k.Konum)
                .ToList();

            return View();
        }


        /* ---------- VER (POST) ---------- */
        [HttpPost]
        public IActionResult VerPost(int UrunID, int KisiID, int Adet)
        {
            var urun = _context.Urunler.Find(UrunID);
            var kisi = _context.Kisiler.Find(KisiID);

            if (urun == null || kisi == null)
            {
                ModelState.AddModelError("", "Ürün veya kişi seçimi geçersiz.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Urunler = _context.Urunler.ToList();
                ViewBag.Kisiler = _context.Kisiler
                    .Include(k => k.Birim)
                    .Include(k => k.Konum)
                    .ToList();
                return View("Ver");
            }

            var onceki = _context.Depolar
                .FirstOrDefault(d => d.SeriNo == urun.SeriNo && d.Aktivmi);
            if (onceki != null) onceki.Aktivmi = false;

            var adminName = HttpContext.Session.GetString("admin");
            var admin = _context.Adminler.FirstOrDefault(a => a.Name == adminName);
            if (admin == null) return RedirectToAction("Index", "Admin");

            var yeni = new Depo
            {
                AdminID = admin.ID,
                UrunID = urun.ID,
                KisiID = kisi.ID,
                Adet = Adet,
                SeriNo = urun.SeriNo,
                Tarih = DateTime.Now,
                Aktivmi = true,
                DepodanMi = (onceki == null),
                OncekiKisiID = onceki?.KisiID
            };

            urun.BostaMi = false;
            urun.AtamaSayisi += 1; // ← 🌟 Atama sayısını artır

            _context.Depolar.Add(yeni);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }


        /* ---------- ATA (GET) ---------- */
        [HttpGet]
        [HttpGet]
        public IActionResult Ata(string seriNo)
        {
            // 1. Önce depoda aktif bir işlem var mı kontrol et
            var islem = _context.Depolar
                .Include(d => d.Urun)
                .FirstOrDefault(d => d.SeriNo == seriNo && d.Aktivmi);

            // 2. Eğer daha önce hiç atanmamışsa sadece ürün tablosundan al
            if (islem == null)
            {
                var urun = _context.Urunler.FirstOrDefault(u => u.SeriNo == seriNo);
                if (urun == null) return NotFound();

                ViewBag.SelectedUrunID = urun.ID;
                ViewBag.SelectedSeriNo = urun.SeriNo;
            }
            else
            {
                ViewBag.SelectedUrunID = islem.UrunID;
                ViewBag.SelectedSeriNo = islem.SeriNo;
            }

            // 3. Ortak ViewBag verileri (hepsi aynı sayfayı kullanıyor)
            ViewBag.Urunler = _context.Urunler
                .Where(u => u.CalisiyorMu)
                .ToList();

            ViewBag.Kisiler = _context.Kisiler
                .Include(k => k.Birim)
                .Include(k => k.Konum)
                .ToList();

            return View("Ver"); // aynı formu kullanıyoruz
        }

        /* ---------- ATA (POST) ---------- */
        [HttpPost]
        public IActionResult AtaPost(string seriNo, int yeniKisiId)
        {
            var eski = _context.Depolar.FirstOrDefault(d => d.SeriNo == seriNo && d.Aktivmi);
            var urun = _context.Urunler.FirstOrDefault(u => u.SeriNo == seriNo);
            var kisi = _context.Kisiler.Find(yeniKisiId);

            if (eski == null || urun == null || kisi == null)
                return RedirectToAction("Index");

            eski.Aktivmi = false;

            var adminName = HttpContext.Session.GetString("admin");
            var admin = _context.Adminler.FirstOrDefault(a => a.Name == adminName);
            if (admin == null) return RedirectToAction("Index", "Admin");

            var yeni = new Depo
            {
                AdminID = admin.ID,
                UrunID = urun.ID,
                KisiID = kisi.ID,
                SeriNo = urun.SeriNo,
                Adet = 1,
                Tarih = DateTime.Now,
                Aktivmi = true,
                DepodanMi = false,
                OncekiKisiID = eski.KisiID
            };

            urun.BostaMi = false;
            urun.AtamaSayisi += 1; // ← 🌟 Atama sayısını artır

            _context.Depolar.Add(yeni);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult EskiIslemler(string seriNo = null!)
        {
            var islemler = _context.Depolar
                .Include(d => d.Urun)
                .Include(d => d.Kisi).ThenInclude(k => k.Birim)
                .Include(d => d.Kisi).ThenInclude(k => k.Konum)
                .Include(d => d.Admin)
                .Include(d => d.OncekiKisi)
                /*  ↓↓  BU SATIR KALDIRILDI  —  artık tüm kayıtlar geliyor  */
                // .Where(d => !d.Aktivmi);

                .AsQueryable();                     // filtre lazım olduğu için

            if (!string.IsNullOrWhiteSpace(seriNo))
            {
                islemler = islemler.Where(d => d.SeriNo == seriNo);
                ViewBag.SeriNoFiltre = seriNo;
            }

            var liste = islemler
                .OrderByDescending(d => d.Tarih ?? DateTime.MinValue)
                .ToList();

            return View(liste);
        }

        /* -----------------------------------------------------------
         *  ÜRÜNÜN KONUM TARİHÇESİ
         * ---------------------------------------------------------*/
        public IActionResult Loc(string seriNo)
        {
            if (string.IsNullOrWhiteSpace(seriNo)) return RedirectToAction("Index");

            var islemler = _context.Depolar
                .Include(d => d.Urun)
                .Include(d => d.Kisi).ThenInclude(k => k.Birim)
                .Include(d => d.Kisi).ThenInclude(k => k.Konum)
                .Include(d => d.OncekiKisi)
                .Where(d => d.SeriNo == seriNo)
                .OrderByDescending(d => d.Tarih)
                .ToList();

            ViewBag.SeriNo = seriNo;
            return View("Loc", islemler);
        }

        /* -----------------------------------------------------------
         *  CSV DIŞA AKTAR
         * ---------------------------------------------------------*/
        public IActionResult ExportCsv()
        {
            var islemler = _context.Depolar
                .Include(d => d.Urun)
                .Include(d => d.Kisi)
                    .ThenInclude(k => k.Birim)
                .Include(d => d.Kisi)
                    .ThenInclude(k => k.Konum)
                .Where(d => d.Aktivmi)
                .OrderByDescending(d => d.Tarih)
                .ToList();

            var csv = new System.Text.StringBuilder();
            csv.AppendLine("Tarih,Birim,Ürün Adı,Seri No,Kişi,Konum");

            foreach (var d in islemler)
            {
                var tarih = d.Tarih?.ToString("yyyy-MM-dd HH:mm") ?? "";
                var birim = d.Kisi?.Birim?.BirimAdi ?? "";
                var urunAdi = d.Urun?.UrunAdi ?? "";
                var seriNo = d.SeriNo ?? "";
                var kisiAd = d.Kisi?.Ad ?? "";
                var konum = d.Kisi?.Konum?.KonumAdi ?? "";

                csv.AppendLine($"{tarih},{birim},{urunAdi},{seriNo},{kisiAd},{konum}");
            }

            var bom = new byte[] { 0xEF, 0xBB, 0xBF };
            var contentBytes = System.Text.Encoding.UTF8.GetBytes(csv.ToString());
            var finalBytes = bom.Concat(contentBytes).ToArray();
            return File(finalBytes, "text/csv", "depo_islemleri.csv");
        }
        public IActionResult ExportCsvEskiIslemler()
        {
            var islemler = _context.Depolar
                .Include(d => d.Urun)
                .Include(d => d.Kisi)
                    .ThenInclude(k => k.Birim)
                .Include(d => d.Kisi)
                    .ThenInclude(k => k.Konum)
                .Include(d => d.Admin)
                .Include(d => d.OncekiKisi)
                .Where(d => !d.Aktivmi)
                .OrderByDescending(d => d.Tarih)
                .ToList();

            var csv = "Tarih,Ürün,Seri No,Önceki Sahibi,Kime,Birim,Konum,İade Eden Admin\n";

            foreach (var d in islemler)
            {
                var tarih = d.Tarih?.ToString("yyyy-MM-dd HH:mm") ?? "";
                var urun = d.Urun?.UrunAdi ?? "";
                var seriNo = d.SeriNo ?? "";
                var oncekiSahibi = d.DepodanMi ? "Depodan" : d.OncekiKisi?.Ad ?? "-";
                var kime = d.Kisi?.Ad ?? "";
                var birim = d.Kisi?.Birim?.BirimAdi ?? "";
                var konum = d.Kisi?.Konum?.KonumAdi ?? "";
                var admin = d.Admin?.Name ?? "";

                csv += $"{tarih},{urun},{seriNo},{oncekiSahibi},{kime},{birim},{konum},{admin}\n";
            }

            var bom = new byte[] { 0xEF, 0xBB, 0xBF };
            var contentBytes = System.Text.Encoding.UTF8.GetBytes(csv);
            var finalBytes = bom.Concat(contentBytes).ToArray();

            return File(finalBytes, "text/csv", "eski_islemler.csv");
        }

        /* ---------- İ A D E  (Kişiden → Depo) ---------- */
        [HttpGet]
        public IActionResult IadeEt(int id)
        {
            // 1) Aktif zimmeti bul
            var aktif = _context.Depolar
                                .Include(d => d.Urun)
                                .FirstOrDefault(d => d.ID == id && d.Aktivmi);

            if (aktif == null) return RedirectToAction("Index");   // bulunamadı / zaten pasif

            // 2) Eski kaydı kapat
            aktif.Aktivmi = false;

            // 3) Admin bilgisi
            var adminName = HttpContext.Session.GetString("admin");
            var admin = _context.Adminler.FirstOrDefault(a => a.Name == adminName);
            if (admin == null) return RedirectToAction("Index", "Admin");

            // 4) Yeni “Depo iadesi” kaydı
            var iade = new Depo
            {
                AdminID = admin.ID,
                UrunID = aktif.UrunID,
                KisiID = null,            // ← Depo
                OncekiKisiID = aktif.KisiID,    // önceki sahibi
                Adet = aktif.Adet,
                SeriNo = aktif.SeriNo,
                Tarih = DateTime.Now,
                Aktivmi = false,           // depoda aktif zimmet yok
                DepodanMi = false            // kişiden depoya
            };

            // 5) Ürün stoğa döndü
            aktif.Urun.BostaMi = true;

            _context.Depolar.Add(iade);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }






    }
}
