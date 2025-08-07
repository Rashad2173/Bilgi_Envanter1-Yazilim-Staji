using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Bilgi_Envanter1.Data;
using System.Linq;

namespace Bilgi_Envanter1.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

       
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }



        [HttpPost]
        public IActionResult Index(string name, string password)
        {
            var admin = _context.Adminler
                .FirstOrDefault(a => a.Name == name && a.Password == password);

            if (admin != null)
            {
                HttpContext.Session.SetString("admin", admin.Name); // admin adı
                HttpContext.Session.SetInt32("adminId", admin.ID);  // 🔥 admin ID (gereken)
                return RedirectToAction("Index", "Urun");
            }

            ViewBag.Error = "Kullanıcı adı veya şifre hatalı.";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }
    }
}
