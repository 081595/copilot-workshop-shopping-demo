using Microsoft.AspNetCore.Mvc;
using ShoppingDemo.Services;

namespace ShoppingDemo.ViewComponents;

/// <summary>導覽列上的購物車數量徽章。</summary>
public class CartBadgeViewComponent : ViewComponent
{
    private readonly CartService _cartService;

    public CartBadgeViewComponent(CartService cartService)
    {
        _cartService = cartService;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        return View(await _cartService.CountAsync());
    }
}
