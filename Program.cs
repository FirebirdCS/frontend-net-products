using BlazorApp.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

// Configure HTTP client for API calls
var backendUrl = builder.Configuration["BackendApi:BaseUrl"] ?? "http://localhost:5070/";
Console.WriteLine($"Configuring backend API URL: {backendUrl}");

builder.Services.AddHttpClient("BackendAPI", client =>
{
    client.BaseAddress = new Uri(backendUrl);
    client.Timeout = TimeSpan.FromSeconds(30);
    client.DefaultRequestHeaders.Add("Accept", "application/json");
    client.DefaultRequestHeaders.Add("User-Agent", "BlazorApp/1.0");
});

builder.Services.AddScoped<IProductoService, ProductoService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

Console.WriteLine("Blazor application started successfully");
Console.WriteLine($"Backend API configured at: {backendUrl}");

app.Run();
