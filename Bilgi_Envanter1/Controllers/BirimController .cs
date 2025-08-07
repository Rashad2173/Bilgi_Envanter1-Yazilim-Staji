using Microsoft.AspNetCore.Mvc;
using Bilgi_Envanter1.Data;
using Bilgi_Envanter1.Models;
using System.Linq;
using Bilgi_Envanter1.Filters;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Bilgi_Envanter1.Controllers
{
    [AdminAuthFilter]
    public class BirimController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BirimController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var birimler = _context.Birimler
                .Include(b => b.Konum)
                .ToList();
            return View(birimler);
        }

        [HttpGet]
        public IActionResult Ekle()
        {
            ViewBag.Konumlar = new SelectList(_context.Konumlar.ToList(), "ID", "KonumAdi");
            return View();
        }

        [HttpPost]
        public IActionResult Ekle(Birim birim)
        {
            if (ModelState.IsValid)
            {
                _context.Birimler.Add(birim);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            // Hataları consola yazalım (istersen burayı kaldırabilirsin)
            foreach (var kv in ModelState)
            {
                foreach (var error in kv.Value.Errors)
                {
                    Console.WriteLine($"[ModelState Error] {kv.Key}: {error.ErrorMessage}");
                }
            }

            ViewBag.Konumlar = new SelectList(_context.Konumlar.ToList(), "ID", "KonumAdi", birim.KonumID);
            return View(birim);
        }

        [HttpGet]
        public IActionResult Duzenle(int id)
        {
            var birim = _context.Birimler.Find(id);
            if (birim == null) return NotFound();

            ViewBag.Konumlar = new SelectList(_context.Konumlar.ToList(), "ID", "KonumAdi", birim.KonumID);
            return View(birim);
        }

        [HttpPost]
        public IActionResult Duzenle(Birim birim)
        {
            if (ModelState.IsValid)
            {
                _context.Birimler.Update(birim);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.Konumlar = new SelectList(_context.Konumlar.ToList(), "ID", "KonumAdi", birim.KonumID);
            return View(birim);
        }

        public IActionResult Sil(int id)
        {
            var birim = _context.Birimler.Find(id);
            if (birim != null)
            {
                _context.Birimler.Remove(birim);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
        public IActionResult ExportCsv()
        {
            var data = _context.Birimler
                .Include(x => x.Konum)
                .Select(x => new
                {
                    x.ID,
                    x.BirimAdi,
                    KonumAdi = x.Konum.KonumAdi
                })
                .ToList();

            var csv = new System.Text.StringBuilder();
            csv.AppendLine("ID,Birim Adı,Konum Adı");

            foreach (var x in data)
            {
                csv.AppendLine($"{x.ID},{x.BirimAdi},{x.KonumAdi}");
            }

            var bom = new byte[] { 0xEF, 0xBB, 0xBF };
            var contentBytes = System.Text.Encoding.UTF8.GetBytes(csv.ToString());
            var finalBytes = bom.Concat(contentBytes).ToArray();
            return File(finalBytes, "text/csv", "birimler.csv");
        }

    }
}
