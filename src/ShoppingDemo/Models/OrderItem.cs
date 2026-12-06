namespace ShoppingDemo.Models;

public class OrderItem
{
    public int Id { get; set; }

    public int OrderId { get; set; }
    public Order? Order { get; set; }

    /// <summary>來源商品；商品被刪除後為 null，訂單仍保有名稱與單價快照。</summary>
    public int? ProductId { get; set; }
    public Product? Product { get; set; }

    /// <summary>下單當下的商品名稱快照。</summary>
    public string ProductName { get; set; } = string.Empty;

    /// <summary>下單當下的單價快照。</summary>
    public int UnitPrice { get; set; }

    public int Quantity { get; set; }

    public int Subtotal => UnitPrice * Quantity;
}
