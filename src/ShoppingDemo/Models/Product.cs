using System.ComponentModel.DataAnnotations;

namespace ShoppingDemo.Models;

public class Product
{
    public int Id { get; set; }

    [Display(Name = "商品名稱")]
    [Required(ErrorMessage = "請輸入商品名稱")]
    [StringLength(100, ErrorMessage = "商品名稱不可超過 100 字")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "分類")]
    [Required(ErrorMessage = "請輸入分類")]
    [StringLength(50, ErrorMessage = "分類不可超過 50 字")]
    public string Category { get; set; } = string.Empty;

    [Display(Name = "商品說明")]
    [StringLength(1000, ErrorMessage = "商品說明不可超過 1000 字")]
    public string? Description { get; set; }

    /// <summary>單價，新台幣整數元。</summary>
    [Display(Name = "單價（NT$）")]
    [Range(1, 1000000, ErrorMessage = "單價需介於 1 到 1,000,000 元")]
    public int Price { get; set; }

    /// <summary>庫存數量（目前僅顯示，結帳時不檢查也不扣減）。</summary>
    [Display(Name = "庫存")]
    [Range(0, 9999, ErrorMessage = "庫存需介於 0 到 9,999")]
    public int Stock { get; set; }
}
