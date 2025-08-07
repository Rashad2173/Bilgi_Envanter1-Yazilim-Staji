using Bilgi_Envanter1.Data;
using Bilgi_Envanter1.Models;
using Bilgi_Envanter1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc;
using System;

namespace Bilgi_Envanter1.Controllers
{
    public class KonumController : Controller
    {
        private readonly ApplicationDbContext _context;

        public KonumController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Ekle()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Ekle(Konum konum)
        {
            if (ModelState.IsValid)
            {
                _context.Konumlar.Add(konum);
                _context.SaveChanges();
                return RedirectToAction("Index", "Birim");
            }

            return View(konum);
        }
    }
}
