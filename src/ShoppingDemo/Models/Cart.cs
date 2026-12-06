namespace ShoppingDemo.Models;

public class Cart
{
    public int Id { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public List<CartItem> Items { get; set; } = new();

    /// <summary>購物車總金額（不存資料庫，由明細計算）。</summary>
    public int TotalAmount => Items.Sum(i => i.Subtotal);

    public int TotalQuantity => Items.Sum(i => i.Quantity);
}
