using System.Security.Claims;
using DarthNotes.DB;
using DarthNotes.DB.Repositories;
using DarthNotes.Web.Mapping;
using DarthNotes.Web.Services;
using DarthNotes.Web.Services.Auth;
//using Mapster;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
ConfigureDatabase(builder.Services, builder.Configuration);
ConfigureServices(builder.Services, builder.Configuration);

var app = builder.Build();

var updateDbConfig = builder.Configuration["AutoUpdateDatabase"];
if (!String.IsNullOrWhiteSpace(updateDbConfig) &&
    updateDbConfig.Equals(bool.TrueString, StringComparison.OrdinalIgnoreCase))
{
    Console.WriteLine("Updating Database");
    UpdateDatabase(app);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();

void ConfigureServices(IServiceCollection services, IConfiguration configuration)
{
    builder.Services.AddHttpContextAccessor();
    services.AddControllersWithViews();

    // Add authentication
    services.AddAuthentication(options =>
        {
            options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = GoogleDefaults.AuthenticationScheme;
        })
        .AddCookie(o =>
        {
            o.Cookie.SameSite = SameSiteMode.None;
            o.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            o.Events = new CookieAuthenticationEvents()
            {
                OnSigningIn = async context =>
                {
                    var identity = (ClaimsIdentity)context.Principal.Identity;

                    var email = identity.FindFirst(ClaimTypes.Email)?.Value;

                    if (!String.IsNullOrEmpty(email))
                    {
                        var userService = context.HttpContext.RequestServices.GetRequiredService<IUserService>();

                        var dbUserId = await userService.GetUserIdAsync(email);

                        if (dbUserId.HasValue)
                        {
                            identity.AddClaim(new Claim("Id", dbUserId.Value.ToString()));
                        }
                    }
                }
            };
        })
        .AddGoogle(options =>
        {
            options.ClientId = configuration["Authentication:Google:ClientId"];
            options.ClientSecret = configuration["Authentication:Google:ClientSecret"];
        });

    services.AddScoped<IUserService, UserService>();
    services.AddScoped<INotesService, NotesService>();
    services.AddScoped<IUserContext, UserContext>();
    
    services.AddSingleton<Mapper>();

    //builder.Services.AddMapster();
}

void ConfigureDatabase(IServiceCollection services, IConfiguration configuration)
{
    services.AddDbContext<Database>(options =>
        options.UseSqlServer(
                builder.Configuration.GetConnectionString("DefaultConnection"))
            .LogTo(Console.WriteLine, new List<string>() { DbLoggerCategory.Database.Command.Name },
                LogLevel.Information, null)
    );
    services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));
    services.AddScoped<IUnitOfWork, UnitOfWork>();
    services.AddScoped<INotesRepository, NotesRepository>();
}

void UpdateDatabase(WebApplication application)
{
    using (var scope = application.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<Database>();
        db.Database.Migrate();
    }
}