using FluentValidation;
using FreeBilling_PluralSight._10_.Api;
using FreeBilling_PluralSight._10_.Data;
using FreeBilling_PluralSight._10_.Service;
using FreeBilling_PluralSight._10_.Service.impl;
using FreeBilling_PluralSight._10_.Validatiors;
using Mapster;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<BillingContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));

builder.Services.AddRazorPages();
builder.Services.AddTransient<IEmailService, EmailService>();
builder.Services.AddScoped<IBillingRepository, BillingRepository>();

builder.Services.AddValidatorsFromAssemblyContaining<TimeBillModelValidator>();

TypeAdapterConfig.GlobalSettings.Scan(Assembly.GetEntryAssembly()!);

builder.Services.AddControllers();

var app = builder.Build();

if (builder.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

//app.Run(async context =>
//{
//    await context.Response.WriteAsync("<html><body><h1>Welcome to FreeBilling</h1></body></html>");
//});

app.UseDefaultFiles();

app.UseStaticFiles();

app.MapRazorPages();

app.MapControllers();

TimeBillApi.Register(app);

app.Run();
