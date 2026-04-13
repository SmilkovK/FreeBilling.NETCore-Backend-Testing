using FreeBilling_PluralSight._10_.Entities;
using Microsoft.EntityFrameworkCore;

namespace FreeBilling_PluralSight._10_.Data
{
    public class BillingRepository : IBillingRepository
    {
        private readonly BillingContext _context;
        private readonly ILogger<BillingRepository> _logger;
        public BillingRepository(BillingContext context, ILogger<BillingRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<Employee>> GetEmployees()
        {
            try
            {
                return await _context.Employees
                        .OrderBy(x => x.Name)
                        .ToListAsync();
            }
            catch (Exception ex)
            {

                _logger.LogError($"Could not get employees: {ex.Message}");
                throw;
            }
        }

        public async Task<IEnumerable<Customer>> GetCustomers()
        {
            try
            {
                //throw new Exception("Test exception for logging");
                return await _context.Customers
                        .OrderBy(x => x.CompanyName)
                        .ToListAsync();
            }
            catch (Exception ex)
            {

                _logger.LogError($"Could not get customers: {ex.Message}");
                throw;
            }
        }

        public async Task<Customer?> GetCustomer(int id)
        {
            try
            {
                return await _context.Customers
                        .FindAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Could not get customer with id {id}: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> SaveChanges()
        {
            try
            {
                return await _context.SaveChangesAsync() > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Could not save to the database: {ex.Message}");
                throw;
            }
        }

        public async Task<IEnumerable<Customer>> GetCustomersWithAdresses()
        {
            try
            {
                return await _context.Customers
                        .Include(x => x.Adress)
                        .OrderBy(x => x.CompanyName)
                        .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Could not get cusstomers with adresses: {ex.Message}");
                throw;
            }
        }

        public async Task<TimeBill?> GetTimeBill(int id)
        {
            try
            {
                return await _context.TimeBills
                    .Include(x => x.Employee)
                    .Include(x => x.Customer)
                    .ThenInclude(x => x!.Adress)
                    .FirstOrDefaultAsync(x => x.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Could not get time bill with id {id}: {ex.Message}");
                throw;
            }
        }

        public void AddEntity<T>(T entity) where T : notnull
        {
            _context.Add(entity);
        }

        public async Task<IEnumerable<TimeBill>> GetTimeBillsForCustomer(int id)
        {
           return await _context.TimeBills
                .Where(x => x.CustomerId != null && x.CustomerId == id)
                .Include(x => x.Customer)
                .Include(x => x.Employee)
                .ToListAsync();
        }

        public async Task<TimeBill?> GetTimeBillForCustomer(int customerId, int timeBillId)
        {
            return await _context.TimeBills.Where(x => x.CustomerId != null && x.CustomerId == customerId && x.Id == timeBillId)
                .Include(x => x.Customer)
                .Include(x => x.Employee)
                .FirstOrDefaultAsync();
        }
    }
}