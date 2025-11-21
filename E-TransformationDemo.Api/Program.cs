using E_TransformationDemo.Application.Interfaces;
using E_TransformationDemo.Application.Services;
using E_TransformationDemo.Domain.Interfaces;
using E_TransformationDemo.Infrastructure.Context;
using E_TransformationDemo.Infrastructure.Extentiton;
using E_TransformationDemo.Infrastructure.Interfaces;
using E_TransformationDemo.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"));
});
builder.Services.AddScoped<IInvoiceRepository, InvoiceRepository>();
builder.Services.AddScoped<IInvoiceLogs, InvoiceStatusLogRepository>();
builder.Services.AddScoped<IInvoiceService, InvoiceService>();
builder.Services.AddScoped<IInvoiceStatusLogService, InvoiceStatusLogService>();
builder.Services.AddScoped<IMockService,MockService>();
builder.Services.AddMemoryCache();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate(); 
}
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
