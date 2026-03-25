using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AzureExperiments.Pages;

public class IndexModel : PageModel
{
    public void OnGet()
    {
        // throw new Exception("Testing App Insights");
        ViewData["Greetings"] = HttpContext.RequestServices.GetService<IConfiguration>()?["Greetings"];
    }
}
