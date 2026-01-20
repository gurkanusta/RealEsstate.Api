using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RealEsstate.Api.Extensions;

namespace RealEsstate.Api.Pages
{
    public class LogoutModel : PageModel
    {
        public IActionResult OnGet()
        {
            HttpContext.Session.RemoveJwtToken();
            HttpContext.Session.Clear();
            return RedirectToPage("/Index");
        }
    }
}
