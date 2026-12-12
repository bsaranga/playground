using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

[ResponseCache(Duration = 300, Location = ResponseCacheLocation.Any, VaryByHeader = "HX-Request")]
public class IndexModel : PageModel
{
    public void OnGet()
    {
    }
}
