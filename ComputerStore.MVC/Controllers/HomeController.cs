using ComputerStore.MVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace ComputerStore.MVC.Controllers
{
    public class HomeController : Controller
    {
        // 1. Khai báo 2 biến ở bên ngoài
        private readonly ComputerStoreDbContext _context;
        private readonly ILogger<HomeController> _logger;

        // 2. GỘP CHUNG 2 BIẾN VÀO MỘT HÀM KHỞI TẠO DUY NHẤT
        public HomeController(ComputerStoreDbContext context, ILogger<HomeController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // --- CÁC HÀM BÊN DƯỚI GIỮ NGUYÊN ---

        public IActionResult Index()
        {
            return View();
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

        // Hàm xử lý tìm kiếm 
        [HttpGet]
        public async Task<IActionResult> SearchAPI(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return Json(new List<object>());
            }

            var results = await _context.Products
                .Where(p => p.ProductName.Contains(keyword))
                .Select(p => new {
                    id = p.ProductId,
                    name = p.ProductName,
                    price = p.Price,
                    image = string.IsNullOrEmpty(p.ImageUrl) ? "https://via.placeholder.com/50" : p.ImageUrl
                })
                .Take(5)
                .ToListAsync();

            return Json(results);
        }
    }
}