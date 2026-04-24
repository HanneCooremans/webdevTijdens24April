using PeopleManager.Sdk;
using PeopleManager.Ui.Mvc.Settings;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var tableSettings = builder.Configuration
    .GetSection(nameof(TableSettings))
    .Get<TableSettings>();

if (tableSettings is null)
{
    throw new InvalidOperationException($"{nameof(TableSettings)} is not configured.");
}

builder.Services.AddSingleton(tableSettings);

var apiSettings = builder.Configuration
    .GetSection(nameof(ApiSettings))
    .Get<ApiSettings>();
if (apiSettings is null)
{
    throw new InvalidOperationException($"{nameof(ApiSettings)} is not configured.");
}

builder.Services.AddHttpClient("PeopleManagerApi", options =>
{
    options.BaseAddress = new Uri(apiSettings.BaseUrl);
});

//Add Services
builder.Services.AddScoped<FunctionSdk>();
builder.Services.AddScoped<PersonSdk>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
