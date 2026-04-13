using FreeBilling_PluralSight._10_.Entities;
using FreeBilling_PluralSight._10_.Models;
using Mapster;

namespace FreeBilling_PluralSight._10_.Data
{
    public class MappingConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<TimeBillModel, TimeBill>()
                .TwoWays()
                .Map(x => x.BillingRate, s => s.BillingRate)
                .Map(x => x.CustomerId, s => s.CustomerId)
                .Map(x => x.EmployeeId, s => s.EmployeeId)
                .Map(x => x.Hours, s => s.Hours)
                .Map(x => x.WorkPerformed, s => s.WorkPerformed)
                .Map(x => x.Date, s => s.Date);

        }
    }
}
