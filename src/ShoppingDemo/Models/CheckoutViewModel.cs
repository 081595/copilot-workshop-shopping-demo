using System.ComponentModel.DataAnnotations;

namespace ShoppingDemo.Models;

public class CheckoutViewModel
{
    [Display(Name = "收件人")]
    [Required(ErrorMessage = "請輸入收件人姓名")]
    [StringLength(50, ErrorMessage = "姓名不可超過 50 字")]
    public string CustomerName { get; set; } = string.Empty;

    [Display(Name = "聯絡電話")]
    [Required(ErrorMessage = "請輸入聯絡電話")]
    [RegularExpression(@"^[0-9\-+ ]{8,15}$", ErrorMessage = "電話格式不正確（8–15 碼數字）")]
    public string Phone { get; set; } = string.Empty;

    [Display(Name = "收件地址")]
    [Required(ErrorMessage = "請輸入收件地址")]
    [StringLength(200, ErrorMessage = "地址不可超過 200 字")]
    public string Address { get; set; } = string.Empty;

    /// <summary>結帳頁顯示用的購物車（不由表單繫結）。</summary>
    public Cart? Cart { get; set; }
}
