using System.Globalization;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Practic_MPIS_AndreevaD.D_.Data;

namespace Practic_MPIS_AndreevaD.D_
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var connectionString = builder.Configuration.GetConnectionString("TeploobmenConnectionString");

            builder.Services.AddDbContext<TeploobmenContext>(o => o.UseSqlite(connectionString));

            builder.Services.AddControllersWithViews(options =>
            {
                var messages = options.ModelBindingMessageProvider;
                messages.SetMissingBindRequiredValueAccessor(x => $"Не указано значение для поля {x}.");
                messages.SetValueMustNotBeNullAccessor(x => $"Поле {x} не может быть пустым.");
                messages.SetValueMustBeANumberAccessor(x => $"Поле {x} должно быть числом.");
                messages.SetAttemptedValueIsInvalidAccessor((x, y) => $"Некорректное значение '{x}' для поля {y}.");
                messages.SetNonPropertyAttemptedValueIsInvalidAccessor(x => $"Некорректное значение '{x}'.");
                messages.SetUnknownValueIsInvalidAccessor(x => $"Некорректное значение для поля {x}.");
                messages.SetValueIsInvalidAccessor(x => $"Некорректное значение '{x}'.");
            });

            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/login";
                    options.Cookie.Name = "Secret";
                });
            builder.Services.AddAuthorization();

            builder.Services.Configure<RequestLocalizationOptions>(options =>
            {
                var ruCulture = new CultureInfo("ru-RU");
                options.DefaultRequestCulture = new RequestCulture(ruCulture);
                options.SupportedCultures = new List<CultureInfo> { ruCulture };
                options.SupportedUICultures = new List<CultureInfo> { ruCulture };
            });

            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
            }

            app.UseRequestLocalization();

            app.UseStaticFiles();
            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}