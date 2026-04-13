
using FluentValidation;
using FreeBilling_PluralSight._10_.Models;

namespace FreeBilling_PluralSight._10_.Validatiors
{
    public class ValidateEndpointFilter<T> : IEndpointFilter
        where T : class
    {
        public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
        {
            var validator = context.HttpContext.RequestServices.GetRequiredService<IValidator<T>>();

            var model = context.Arguments.OfType<T>().FirstOrDefault();

            if (model == null)
            {
                var validation = await validator.ValidateAsync(model);

                if (!validation.IsValid)
                {
                    return Results.ValidationProblem(validation.ToDictionary());
                }
            }
            return await next(context);
        }
    }
}
