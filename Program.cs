using ElectronicSignature.Models;

using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configure logging from appsettings.json
builder.Logging.AddConfiguration(builder.Configuration.GetSection("Logging"));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
 
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Generate nonce
app.Use(async (context, next) =>
{
    var nonce = Guid.NewGuid().ToString("N");
    context.Items["CspNonce"] = nonce;
    await next();
});

// Configure Content Security Policy
app.UseCsp(options =>
{
    options.DefaultSources(s => s.Self())
           .ScriptSources(s => s.Self().CustomSources("https://cdn.jsdelivr.net", "https://cdnjs.cloudflare.com"))
           .StyleSources(s => s.Self())
           .ConnectSources(s => s.Self()
                                .CustomSources("http://localhost:61512", "wss://localhost:44301", "wss://localhost:44311"));
});







app.UseEndpoints(endpoints =>
{
    endpoints.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}");
});

app.Run();
