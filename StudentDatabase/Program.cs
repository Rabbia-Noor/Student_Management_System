using MudBlazor.Services;
using StudentDatabase.Components;
using StudentDatabase.Services;

var builder = WebApplication.CreateBuilder(args);

// Razor & Blazor setup
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddEndpointsApiExplorer();
// Theme and UI
builder.Services.AddMudServices();
builder.Services.AddScoped<ThemeService>();
builder.Services.AddScoped<TeacherService>();
// Call API via HttpClient
builder.Services.AddHttpClient("API", client =>
{
    client.BaseAddress = new Uri("https://localhost:7100"); 
});
builder.Services.AddScoped(sp => sp.GetRequiredService<IHttpClientFactory>().CreateClient("API"));
builder.Services.AddScoped<StudentService>();

// Your custom service to call the API
//builder.Services.AddScoped<StudentService>();

var app = builder.Build();

// Basic middlewares
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAntiforgery(); // Optional

// Razor components only (no MapControllers!)
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
