using Microsoft.EntityFrameworkCore;
using ShoppingDemo.Data;
using ShoppingDemo.Models;

namespace ShoppingDemo.Services;

/// <summary>
/// 購物車服務：以 Session 記住購物車編號（無登入機制），資料存在資料庫的 Cart / CartItem。
/// </summary>
public class CartService
{
    private const string SessionKey = "CartId";
    private const int MaxQuantity = 99;

    private readonly AppDbContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CartService(AppDbContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }

    private ISession Session => _httpContextAccessor.HttpContext!.Session;

    /// <summary>取得目前購物車（含明細與商品）；尚未建立則回傳 null。</summary>
    public async Task<Cart?> GetCartAsync()
    {
        var cartId = Session.GetInt32(SessionKey);
        if (cartId == null) return null;

        var cart = await _context.Carts
            .Include(c => c.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(c => c.Id == cartId);

        if (cart == null) Session.Remove(SessionKey);
        return cart;
    }

    public async Task<int> CountAsync()
    {
        var cartId = Session.GetInt32(SessionKey);
        if (cartId == null) return 0;

        return await _context.CartItems
            .Where(i => i.CartId == cartId)
            .SumAsync(i => (int?)i.Quantity) ?? 0;
    }

    /// <summary>加入商品；已在購物車內就累加數量。商品不存在回傳 false。</summary>
    public async Task<bool> AddItemAsync(int productId, int quantity)
    {
        if (!await _context.Products.AnyAsync(p => p.Id == productId)) return false;

        var cart = await GetCartAsync();
        if (cart == null)
        {
            cart = new Cart();
            _context.Carts.Add(cart);
            await _context.SaveChangesAsync();
            Session.SetInt32(SessionKey, cart.Id);
        }

        var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);
        if (item == null)
        {
            cart.Items.Add(new CartItem { ProductId = productId, Quantity = ClampQuantity(quantity) });
        }
        else
        {
            item.Quantity = ClampQuantity(item.Quantity + quantity);
        }

        await _context.SaveChangesAsync();
        return true;
    }

    /// <summary>修改數量；數量小於 1 視同移除。只會動到目前購物車內的明細。</summary>
    public async Task UpdateQuantityAsync(int itemId, int quantity)
    {
        var cart = await GetCartAsync();
        var item = cart?.Items.FirstOrDefault(i => i.Id == itemId);
        if (item == null) return;

        if (quantity < 1)
        {
            _context.CartItems.Remove(item);
        }
        else
        {
            item.Quantity = ClampQuantity(quantity);
        }
        await _context.SaveChangesAsync();
    }

    public async Task RemoveItemAsync(int itemId)
    {
        var cart = await GetCartAsync();
        var item = cart?.Items.FirstOrDefault(i => i.Id == itemId);
        if (item == null) return;

        _context.CartItems.Remove(item);
        await _context.SaveChangesAsync();
    }

    /// <summary>結帳成功後，讓 Session 忘記這台購物車（購物車本身由 OrderService 刪除）。</summary>
    public void ForgetCart() => Session.Remove(SessionKey);

    private static int ClampQuantity(int quantity) => Math.Clamp(quantity, 1, MaxQuantity);
}
