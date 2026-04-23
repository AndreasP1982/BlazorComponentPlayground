
using BlazorTreeServer;
using BlazorTreeServer.Algorithms;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor()
    .AddInteractiveServerComponents();

builder.Services.AddSingleton<TreeBuilder>();

var app = builder.Build();

// Minimal pipeline for demo purposes
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

//app.MapRazorComponents<App>()
//    .AddInteractiveServerRenderMode();

app.Run();
