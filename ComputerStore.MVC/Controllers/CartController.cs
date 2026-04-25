using Microsoft.AspNetCore.Mvc;
using ComputerStore.MVC.Models;
using ComputerStore.MVC.Helpers; // Gọi thư mục Helpers chứa "công cụ dịch thuật" Session

namespace ComputerStore.MVC.Controllers
{
    public class CartController : Controller
    {
        private readonly ComputerStoreDbContext _context;
        private const string CART_KEY = "MyCart"; // Tên chìa khóa lưu Session

        public CartController(ComputerStoreDbContext context)
        {
            _context = context;
        }

        // 1. Hàm lấy giỏ hàng hiện tại ra (Hàm dùng chung)
        private List<CartItem> GetCartItems()
        {
            var cart = HttpContext.Session.Get<List<CartItem>>(CART_KEY);
            if (cart == null)
            {
                cart = new List<CartItem>(); // Nếu giỏ trống thì phát cho 1 cái giỏ mới
            }
            return cart;
        }

        // 2. Trang hiển thị Giỏ hàng
        public IActionResult Index()
        {
            var cart = GetCartItems();
            return View(cart);
        }

        // 3. Hàm Thêm Sản phẩm vào giỏ
        [HttpPost]
        public IActionResult AddToCart(int productId, int quantity = 1)
        {
            // Tìm sản phẩm trong Database xem có thật không
            var product = _context.Products.FirstOrDefault(p => p.ProductId == productId);
            if (product == null)
            {
                return NotFound("Không tìm thấy sản phẩm!");
            }

            var cart = GetCartItems();
            var existingItem = cart.FirstOrDefault(c => c.ProductId == productId);

            if (existingItem != null)
            {
                // Nếu máy này đã có trong giỏ rồi thì cộng thêm số lượng
                existingItem.Quantity += quantity;
            }
            else
            {
                // Nếu chưa có thì tạo mới và nhét vào giỏ
                cart.Add(new CartItem
                {
                    ProductId = product.ProductId,
                    ProductName = product.ProductName,
                    Price = product.Price,
                    Quantity = quantity,
                    ImageUrl = product.ImageUrl
                });
            }

            // Lưu giỏ hàng mới cập nhật vào lại Session
            HttpContext.Session.Set(CART_KEY, cart);

            // Thêm xong thì chuyển khách sang trang Giỏ hàng để xem
            return RedirectToAction("Index");
        }

        // 4. Hàm Xóa Sản phẩm khỏi giỏ
        public IActionResult RemoveFromCart(int productId)
        {
            var cart = GetCartItems();
            var itemToRemove = cart.FirstOrDefault(c => c.ProductId == productId);

            if (itemToRemove != null)
            {
                cart.Remove(itemToRemove);
                HttpContext.Session.Set(CART_KEY, cart); // Lưu lại Session sau khi xóa
            }

            return RedirectToAction("Index");
        }
    }
}