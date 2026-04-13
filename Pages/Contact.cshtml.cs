using FreeBilling_PluralSight._10_.Entities;
using FreeBilling_PluralSight._10_.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FreeBilling_PluralSight._10_.Pages
{
    public class ContactModel : PageModel
    {
        private readonly IEmailService _emailService;
        public ContactModel(IEmailService emailService)
        {
            this._emailService = emailService;
        }
        public string Title { get; set; } = "Contact me";
        public string Message { get; set; } = "";

        [BindProperty]
        public ContactViewModel Contact { get; set; } = new ContactViewModel();
        public void OnGet()
        {

        }

        public void OnPost()
        {
            if(ModelState.IsValid)
            {
                _emailService.SendEmail("test@test.com", Contact.Email, Contact.Subject, Contact.Message);
                Contact = new ContactViewModel();
                ModelState.Clear();
                Message = "Sent ..";
            }
            else
            {
                Message = "There was an error with your submission. Please try again.";
            }
        }
    }
}
