namespace BookHub
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // ADD MVC
            builder.Services.AddControllersWithViews();

            // ADD SESSION
            builder.Services.AddSession();

            var app = builder.Build();

            // ERROR HANDLING
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");

                app.UseHsts();
            }

            app.UseHttpsRedirection();

            // ENABLE STATIC FILES
            app.UseStaticFiles();

            app.UseRouting();

            // ENABLE SESSION
            app.UseSession();

            app.UseAuthorization();

            // ROUTES
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}