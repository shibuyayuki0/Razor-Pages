using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Razor_Pages.Pages
{
    public class ankertModel : PageModel
    {
        [BindProperty]
        public string FirstName { get; set; }

        [BindProperty]
        public string LastName { get; set; }


        public bool IsAction = true;

        public string ResponseMessage { get; set; }
        public void OnGet()
        {
            ResponseMessage = "アンケートにご協力ください";
        }
        public void OnPost()
        {
            // ボタンが押された（POSTされた）時の処理
            if (!string.IsNullOrEmpty(FirstName) && !string.IsNullOrEmpty(LastName))
            {
                IsAction = false;
                ResponseMessage = $"{FirstName+LastName}さん、回答ありがとうございました！";
            }
            else
            {
                ResponseMessage = $"文字を記入してください";
            }
        }
    }
}
