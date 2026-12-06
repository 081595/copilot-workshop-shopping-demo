using ShoppingDemo.Data;
using ShoppingDemo.Models;

namespace ShoppingDemo.Services;

/// <summary>訂單服務：把購物車轉成訂單。</summary>
public class OrderService
{
    private readonly AppDbContext _context;
    private readonly CartService _cartService;

    public OrderService(AppDbContext context, CartService cartService)
    {
        _context = context;
        _cartService = cartService;
    }

    /// <summary>
    /// 以目前購物車建立訂單：複製商品名稱與單價（快照）、計算總額，
    /// 然後刪除購物車。整個過程在同一次 SaveChanges（單一交易）內完成。
    /// 購物車是空的則回傳 null。
    /// </summary>
    public async Task<Order?> CreateFromCartAsync(CheckoutViewModel model)
    {
        var cart = await _cartService.GetCartAsync();
        if (cart == null || cart.Items.Count == 0) return null;

        var order = new Order
        {
            CustomerName = model.CustomerName.Trim(),
            Phone = model.Phone.Trim(),
            Address = model.Address.Trim(),
            CreatedAt = DateTime.Now,
            TotalAmount = cart.TotalAmount,
            Items = cart.Items.Select(i => new OrderItem
            {
                ProductId = i.ProductId,
                ProductName = i.Product!.Name,
                UnitPrice = i.Product.Price,
                Quantity = i.Quantity
            }).ToList()
        };

        _context.Orders.Add(order);
        _context.Carts.Remove(cart);
        await _context.SaveChangesAsync();

        _cartService.ForgetCart();
        return order;
    }
}
