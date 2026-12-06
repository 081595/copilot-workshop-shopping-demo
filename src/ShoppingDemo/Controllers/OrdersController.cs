using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShoppingDemo.Data;
using ShoppingDemo.Models;
using ShoppingDemo.Services;

namespace ShoppingDemo.Controllers;

/// <summary>結帳與訂單。示範專案沒有登入機制，訂單清單顯示所有訂單。</summary>
public class OrdersController : Controller
{
    private readonly AppDbContext _context;
    private readonly CartService _cartService;
    private readonly OrderService _orderService;

    public OrdersController(AppDbContext context, CartService cartService, OrderService orderService)
    {
        _context = context;
        _cartService = cartService;
        _orderService = orderService;
    }

    // GET: Orders
    public async Task<IActionResult> Index()
    {
        var orders = await _context.Orders
            .OrderByDescending(o => o.Id)
            .ToListAsync();
        return View(orders);
    }

    // GET: Orders/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var order = await _context.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id);
        if (order == null) return NotFound();

        return View(order);
    }

    // GET: Orders/Checkout
    public async Task<IActionResult> Checkout()
    {
        var cart = await _cartService.GetCartAsync();
        if (cart == null || cart.Items.Count == 0) return RedirectToAction("Index", "Cart");

        return View(new CheckoutViewModel { Cart = cart });
    }

    // POST: Orders/Checkout
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout([Bind("CustomerName,Phone,Address")] CheckoutViewModel model)
    {
        var cart = await _cartService.GetCartAsync();
        if (cart == null || cart.Items.Count == 0) return RedirectToAction("Index", "Cart");

        if (!ModelState.IsValid)
        {
            model.Cart = cart;
            return View(model);
        }

        var order = await _orderService.CreateFromCartAsync(model);
        if (order == null) return RedirectToAction("Index", "Cart");

        TempData["Message"] = "訂單已成立，感謝您的購買！";
        return RedirectToAction(nameof(Details), new { id = order.Id });
    }
}
