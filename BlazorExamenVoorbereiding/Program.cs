using BlazorExamenVoorbereiding.Components;
using BlazorExamenVoorbereiding.DataContext;
using BlazorExamenVoorbereiding.Extensions;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddDBService(builder.Configuration);
builder.Services.AddAuthenticationAndAuthorizationServices(builder.Configuration);
builder.Services.AddRequiredMudServices();
builder.Services.AddLocalizationServices();
builder.Services.AddClients(builder.Configuration);
builder.Services.AddApplicationSevice();

var app = builder.Build();


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
