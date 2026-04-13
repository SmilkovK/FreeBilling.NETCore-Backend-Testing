using FreeBilling_PluralSight._10_.Entities;

namespace FreeBilling_PluralSight._10_.Data
{
    public interface IBillingRepository
    {
        Task<IEnumerable<Customer>> GetCustomers();
        Task<IEnumerable<Customer>> GetCustomersWithAdresses();
        Task<IEnumerable<Employee>> GetEmployees();
        Task<Customer?> GetCustomer(int id);
        Task<bool> SaveChanges();
        Task<TimeBill?> GetTimeBill(int id);
        public void AddEntity<T>(T entity) where T : notnull;
        Task<IEnumerable<TimeBill>> GetTimeBillsForCustomer(int id);
        Task<TimeBill?> GetTimeBillForCustomer(int customerId, int timeBillId);
    }
}