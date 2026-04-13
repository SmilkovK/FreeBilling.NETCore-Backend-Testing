using FreeBilling_PluralSight._10_.Data;
using FreeBilling_PluralSight._10_.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace FreeBilling_PluralSight._10_.Controllers
{
    [Route("api/[controller]")]
    public class CustomersController : ControllerBase
    {
        private readonly IBillingRepository _billingRepository;
        private readonly ILogger<CustomersController> _logger;
        public CustomersController(ILogger<CustomersController> logger, IBillingRepository billingRepository)
        {
            _billingRepository = billingRepository;
            _logger = logger;
        }

        [HttpGet("")]
        public async Task<ActionResult<IEnumerable<Customer>>> Get(bool withAdresses = false)
        {
            try
            {
                IEnumerable<Customer> rezult;

                if (withAdresses)
                {
                    rezult = await _billingRepository.GetCustomersWithAdresses();
                }
                else
                {
                    rezult = await _billingRepository.GetCustomers();
                };

                return Ok(rezult);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while getting the customers");
                return Problem($"Exception thrown: {ex.Message}");
            }
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Customer>> GetOne(int id)
        {
            try
            {
                var result = await _billingRepository.GetCustomer(id);

                if (result == null)
                {
                    return NotFound();
                }
                else return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while getting the customer with id {CustomerId}", id);
                return Problem($"Exception thrown: {ex.Message}");
            }
        }
    }
}
