using FreeBilling_PluralSight._10_.Data;
using FreeBilling_PluralSight._10_.Entities;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace FreeBilling_PluralSight._10_.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IBillingRepository _billingRepository;
        public IndexModel(IBillingRepository billingRepository)
        {
            _billingRepository = billingRepository;
        }

        public IEnumerable<Customer>? Customers { get; set; }
        public async Task OnGetAsync()
        {
            Customers = await _billingRepository.GetCustomers();
        }
    }
}
