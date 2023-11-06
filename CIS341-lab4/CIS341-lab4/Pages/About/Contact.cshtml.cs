using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CIS341_lab4.Models;

namespace CIS341_lab4.Pages.About
{
    public class ContactModel : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public Contact? Contact { get; set; }
        public void OnGet()
        {
            Page();
        }
        public IActionResult OnPost()
        {
            Console.WriteLine("Received form data:");
            Console.WriteLine($"Name: {Contact.Name}");
            Console.WriteLine($"Email Address: {Contact.EmailAddress}");
            Console.WriteLine($"Message: {Contact.Message}");

            return new RedirectToPageResult("Thanks");
        }
    }
}
