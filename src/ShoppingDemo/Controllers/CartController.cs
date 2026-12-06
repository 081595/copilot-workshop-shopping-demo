using Microsoft.AspNetCore.Mvc;
using ShoppingDemo.Services;

namespace ShoppingDemo.Controllers;

public class CartController : Controller
{
    private readonly CartService _cartService;

    public CartController(CartService cartService)
    {
        _cartService = cartService;
    }

    // GET: Cart
    public async Task<IActionResult> Index()
    {
        var cart = await _cartService.GetCartAsync();
        return View(cart);
    }

    // POST: Cart/Add
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int productId, int quantity = 1)
    {
        if (!await _cartService.AddItemAsync(productId, quantity)) return NotFound();

        TempData["Message"] = "已加入購物車";
        return RedirectToAction(nameof(Index));
    }

    // POST: Cart/Update
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int itemId, int quantity)
    {
        await _cartService.UpdateQuantityAsync(itemId, quantity);
        return RedirectToAction(nameof(Index));
    }

    // POST: Cart/Remove
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(int itemId)
    {
        await _cartService.RemoveItemAsync(itemId);
        return RedirectToAction(nameof(Index));
    }
}
