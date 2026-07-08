using MudBlazor.Services;
using StudentManagementSystem.Blazor.Components;
using StudentManagementSystem.Blazor.Services;

namespace StudentManagementSystem.Blazor
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();

            builder.Services.AddHttpClient("Api", client =>
            {
                client.BaseAddress = new Uri("https://localhost:44336/");
            });

            builder.Services.AddScoped<IStudentApiService, StudentApiService>();
            builder.Services.AddScoped<IGroupApiService, GroupApiService>();
            builder.Services.AddScoped<ISubjectApiService, SubjectApiService>();
            builder.Services.AddMudServices();

            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseAntiforgery();

            app.MapStaticAssets();
            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();

            app.Run();
        }
    }
}
