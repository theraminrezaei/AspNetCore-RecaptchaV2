using GoogleReCaptcha.Services;

var builder = WebApplication.CreateBuilder(args);

// Register MVC + Razor runtime compilation
builder.Services.AddControllersWithViews().AddRazorRuntimeCompilation();

// Load reCAPTCHA options from configuration
builder.Services.Configure<RecaptchaOptions>(builder.Configuration.GetSection("Recaptcha"));

// Register RecaptchaService with HttpClient
builder.Services.AddHttpClient<IRecaptchaService, RecaptchaService>(client =>
{
    client.BaseAddress = new Uri("https://www.google.com/");
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();