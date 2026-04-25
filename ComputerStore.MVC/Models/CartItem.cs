namespace ComputerStore.MVC.Models
{
    // Đây là "chiếc rổ" nhỏ để đựng từng món hàng khách chọn
    public class CartItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string? ImageUrl { get; set; }

        // Tự động tính Thành tiền = Đơn giá x Số lượng
        public decimal TotalPrice => Price * Quantity;
    }
}