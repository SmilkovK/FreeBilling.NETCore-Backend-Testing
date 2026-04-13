using FluentValidation;
using FreeBilling_PluralSight._10_.Data;
using FreeBilling_PluralSight._10_.Entities;
using FreeBilling_PluralSight._10_.Models;
using FreeBilling_PluralSight._10_.Validatiors;
using Mapster;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace FreeBilling_PluralSight._10_.Api
{
    public static class TimeBillApi
    {
        public static void Register(WebApplication app)
        {
            var group = app.MapGroup("/api/timebills");

            group.MapGet("{id:int}", GetTimeBill).WithName("GetTimeBill");

            group.MapPost("", PostTimeBill).AddEndpointFilter<ValidateEndpointFilter<TimeBillModel>>();
        }

        public static async Task<IResult> GetTimeBill(IBillingRepository repo, int id)
        {
            var bill = await repo.GetTimeBill(id);

            if (bill == null)
            {
                return Results.NotFound();
            }
            else
            {
                return Results.Ok(bill);
            }
        }

        public static async Task<IResult> PostTimeBill(IBillingRepository repo, TimeBillModel bill, IValidator<TimeBillModel> validator)
        {

            var entity = bill.Adapt<TimeBill>();

            /*var entity = new TimeBill()
                {
                CustomerId = bill.CustomerId,
                EmployeeId = bill.EmployeeId,
                Hours = bill.Hours,
                WorkPerformed = bill.WorkPerformed,
                BillingRate = bill.BillingRate,
                Date = bill.Date
            };*/

            repo.AddEntity(entity);

            if(await repo.SaveChanges())
            {
                var newBill = await repo.GetTimeBill(entity.Id);
                return Results.CreatedAtRoute("GetTimeBill", new { id = entity.Id }, newBill);
            }
            else
            {
                return Results.BadRequest();
            }
        }
    }
}   