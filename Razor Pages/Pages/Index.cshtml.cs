using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Razor_Pages.Pages
{
    public class IndexModel : PageModel
    {
        public string Message { get; set; }
        
        public void OnGet()
        {
            Message = "Hello, World z";
        }
    }
}
