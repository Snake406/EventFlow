using Common.Interfaces;
using DataAccess.Context;
using DataAccess.Repositories;
using WebApplication2.Services.DocumentGeneration;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Services.DocumentStorage;
using QuestPDF.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
QuestPDF.Settings.License = LicenseType.Community;

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();


builder.Services.AddControllersWithViews();
builder.Services.AddScoped<IEventRepository, EventDbRepository>();
builder.Services.AddKeyedScoped<IDocumentStorage, NoSaveDocumentStorage>("NoSave");

builder.Services.AddKeyedScoped<IDocumentStorage, HostedDocumentStorage>("Hosted");

// Read the selected storage provider from appsettings.json
string storageProvider =
    builder.Configuration["DocumentStorage:Provider"]
    ?? "NoSave";

// Register the selected implementation
builder.Services.AddScoped<IDocumentStorage>(serviceProvider =>
{
    return serviceProvider
        .GetRequiredKeyedService<IDocumentStorage>(storageProvider);
});

// Register the document factory
builder.Services.AddScoped<EventDocumentFactory>();

// Register the document generation service
builder.Services.AddScoped<DocumentGenerationService>();

//Transient - it creates an instance for every call
//Singleton - it creates ONE instance for all users/calls/requests
//Scoped (most commonly used) - it creates ONE instance for every request
//e.g. end-user => /Books/Create => 1) checks whether book exists 2) adds the book




var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
//app.MapRazorPages();

app.Run();