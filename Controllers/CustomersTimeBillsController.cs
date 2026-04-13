using AspNetCoreGeneratedDocument;
using FreeBilling_PluralSight._10_.Data;
using FreeBilling_PluralSight._10_.Entities;
using Microsoft.AspNetCore.Mvc;

namespace FreeBilling_PluralSight._10_.Controllers
{
    [Route("api/customers/{id:int}/timebills")]
    public class CustomersTimeBillsController : ControllerBase
    {
        private readonly ILogger<CustomersTimeBillsController> _logger;
        private readonly IBillingRepository _billingRepository;
        public CustomersTimeBillsController(ILogger<CustomersTimeBillsController> logger, IBillingRepository billingRepository)
        {
            _logger = logger;
            _billingRepository = billingRepository;
        }
        [HttpGet("")]
        public async Task<ActionResult<IEnumerable<TimeBill>>> GetCustomerTimeBills(int id)
        {
            try
            {
                var result = await _billingRepository.GetTimeBillsForCustomer(id);

                if (!result.Any())
                {
                    return NotFound();
                }
                else
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting time bills for customer {CustomerId}", id);
                return Problem($"Exception thrown: {ex.Message}");
            }
        }
        [HttpGet("{timeBillId:int}")]
        public async Task<ActionResult<TimeBill>> GetCustomerTimeBill(int id, int timeBillId)
        {
            var result = await _billingRepository.GetTimeBillForCustomer(id, timeBillId);

            if (result == null)
            {
                return NotFound();
            }
            else
            {
                return Ok(result);
            }
        }
    }
}
