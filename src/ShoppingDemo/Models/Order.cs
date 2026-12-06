using System.ComponentModel.DataAnnotations;

namespace ShoppingDemo.Models;

public class Order
{
    public int Id { get; set; }

    [Display(Name = "收件人")]
    [Required, StringLength(50)]
    public string CustomerName { get; set; } = string.Empty;

    [Display(Name = "聯絡電話")]
    [Required, StringLength(20)]
    public string Phone { get; set; } = string.Empty;

    [Display(Name = "收件地址")]
    [Required, StringLength(200)]
    public string Address { get; set; } = string.Empty;

    [Display(Name = "下單時間")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    /// <summary>訂單總金額，新台幣整數元（下單當下的快照）。</summary>
    [Display(Name = "訂單金額")]
    public int TotalAmount { get; set; }

    public List<OrderItem> Items { get; set; } = new();
}
