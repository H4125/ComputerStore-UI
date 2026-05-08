using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ComputerStore.MVC.Models;

namespace ComputerStore.MVC.Controllers
{
    // Bùa chú phân quyền giữ nguyên
    [Authorize(Roles = "Manager, Staff")]
    public class AdminController : Controller
    {
        private readonly ComputerStoreDbContext _context;

        // Gọi Database Context vào để làm việc
        public AdminController(ComputerStoreDbContext context)
        {
            _context = context;
        }

        // Trang Tổng quan (Dashboard)
        public IActionResult Index()
        {
            return View();
        }

        // 1. Hàm hiển thị danh sách sản phẩm (LẤY TỪ DATABASE THẬT)
        public async Task<IActionResult> Products()
        {
            // Lấy toàn bộ sản phẩm từ SQL Server đưa ra View
            var products = await _context.Products.ToListAsync();
            return View(products);
        }

        // 2. Hàm GET: Hiển thị form thêm mới
        public IActionResult CreateProduct()
        {
            return View();
        }

        // 3. Hàm POST: Lưu sản phẩm mới vào Database thật
        [HttpPost]
        public async Task<IActionResult> CreateProduct(Product newProduct)
        {
            if (ModelState.IsValid)
            {
                _context.Products.Add(newProduct);
                await _context.SaveChangesAsync(); // Lưu thẳng vào SQL

                TempData["SuccessMessage"] = $"Đã lưu thành công vào CSDL: {newProduct.ProductName}";
                return RedirectToAction("Products");
            }
            return View(newProduct);
        }

        // Trang Quản lý Đơn hàng
        public async Task<IActionResult> Orders()
        {
            // Lấy danh sách đơn hàng, lấy luôn cả thông tin Khách hàng (User) của đơn đó
            var orders = await _context.Orders
                .Include(o => o.User)
                .OrderByDescending(o => o.OrderDate) // Sắp xếp ngày mới nhất lên đầu
                .ToListAsync();

            return View(orders);
        }

        // Trang Quản lý Khách hàng
        public async Task<IActionResult> Customers()
        {
            // Lấy danh sách User, kèm theo các Đơn hàng họ đã đặt để tính tổng tiền
            var customers = await _context.AppUsers
                .Include(u => u.Orders)
                .ToListAsync();

            return View(customers);
        }


        
        public IActionResult RevenueReport()
        {
            return View(); // Nó sẽ tìm file RevenueReport.cshtml trong thư mục Views/Admin
        }

        [HttpGet]
        public async Task<IActionResult> GetDashboardSummary()
        {
            var data = new
            {
                revenue = await _context.Orders.Where(o => o.Status != "Cancelled").SumAsync(o => (decimal?)o.TotalAmount) ?? 0,
                orders = await _context.Orders.CountAsync(),
                products = await _context.Products.CountAsync(),
                customers = await _context.AppUsers.CountAsync(u => u.Role == "Member")
            };
            return Json(data);
        }
        //Tinh tổng doanh thu theo tháng
        [HttpGet]
        public async Task<IActionResult> GetRevenueData()
        {
            var currentYear = DateTime.Now.Year;
            var rawData = await _context.Orders
                .Where(o => o.OrderDate.HasValue && o.OrderDate.Value.Year == currentYear && o.Status != "Cancelled")
                .GroupBy(o => o.OrderDate.Value.Month)
                .Select(g => new { Month = g.Key, Total = g.Sum(o => o.TotalAmount) }).ToListAsync();

            var result = Enumerable.Range(1, 12).Select(m => new {
                label = $"Tháng {m}",
                value = rawData.FirstOrDefault(d => d.Month == m)?.Total ?? 0
            });
            return Json(result);
        }
        //thống kê top 5 sản phẩm bán chạy
        [HttpGet]
        public async Task<IActionResult> GetTopProducts()
        {
            var data = await _context.OrderDetails
                .GroupBy(od => od.ProductId)
                .Select(g => new {
                    productName = _context.Products.Where(p => p.ProductId == g.Key).Select(p => p.ProductName).FirstOrDefault() ?? "Ẩn",
                    quantity = g.Sum(od => od.Quantity)
                }).OrderByDescending(x => x.quantity).Take(5).ToListAsync();
            return Json(data);
        }
    }
}