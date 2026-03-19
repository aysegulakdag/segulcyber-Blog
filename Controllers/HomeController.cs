using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext _context;

        public HomeController(ILogger<HomeController> logger, AppDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        // ANA SAYFA
        public async Task<IActionResult> Index()
        {
          
            var sonYazilar = await _context.Yazilar
                .Where(y => y.YayindaMi == true)
                .OrderByDescending(y => y.OlusturulmaTarihi)
                .Take(3)
                .ToListAsync();

            return View(sonYazilar);
        }

       
        public async Task<IActionResult> Yazilar()
        {
            
            var tumYazilar = await _context.Yazilar
                .Where(y => y.YayindaMi == true)
                .OrderByDescending(y => y.OlusturulmaTarihi)
                .ToListAsync();

            return View(tumYazilar);
        }

      
        public async Task<IActionResult> YaziDetay(int id)
        {
           
            var yazi = await _context.Yazilar.FindAsync(id);

            if (yazi == null || yazi.YayindaMi == false)
            {
                return NotFound();
            }

            return View(yazi);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}