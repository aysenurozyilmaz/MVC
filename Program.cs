using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using StoreApp.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<RepositoryContext>(Options =>
{
    Options.UseSqlite(builder.Configuration.GetConnectionString("sqlconnection"));
}
);

var app = builder.Build();

app.UseHttpsRedirection();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
pattern: "{Controller=Home}/{Action=Index}/{id?}");

app.Run();
