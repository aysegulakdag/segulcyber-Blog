using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using System.Threading.Tasks;
using System;

namespace WebApplication1.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }
            
        public async Task<IActionResult> Index()
        {
            var yazilar = await _context.Yazilar.ToListAsync();
            return View(yazilar);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            if (username == "admin" && password == "12345")
            {
                return RedirectToAction("Index");
            }
            ViewBag.Error = "Kullanıcı adı veya şifre hatalı!";
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> YaziIslemleri(int? id)
        {
            if (id == null)
            {
                return View();
            }

            var yazi = await _context.Yazilar.FindAsync(id);
            if (yazi == null) return NotFound();

            return View(yazi);
        }

        [HttpPost]
        public async Task<IActionResult> YaziIslemleri(Yazi yazi)
        {
            if (yazi.Id == 0)
            {
                yazi.OlusturulmaTarihi = DateTime.Now;
                _context.Add(yazi);
            }
            else
            {
                _context.Update(yazi);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Sil(int id)
        {
            var yazi = await _context.Yazilar.FindAsync(id);
            if (yazi != null)
            {
                _context.Yazilar.Remove(yazi);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }
    }
}