using SuperWindowsServer.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMemoryCache();
builder.Services.AddRouting(options =>
{
    options.LowercaseUrls = true;
});
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<ContentService>();
builder.Services.AddSingleton<IContentService>(sp => sp.GetRequiredService<ContentService>());
builder.Services.AddSingleton<PageViewModelFactory>();
builder.Services.AddSingleton<IEnquiryService, EnquiryService>();

var app = builder.Build();

// Validate all JSON content files at startup
app.Services.GetRequiredService<ContentService>().ValidateAllAtStartup();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllers();

app.Run();
