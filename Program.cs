using BW_Web_Portal.Data;
using BW_Web_Portal.Data.AccessService;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.Identity.Web;
using Microsoft.Identity.Web.UI;
using Microsoft.AspNetCore.Identity;
using System;
using System.Threading.Tasks;

using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MudBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

var initialScopes = builder.Configuration["DownstreamApi:Scopes"]?.Split(' ') ?? builder.Configuration["MicrosoftGraph:Scopes"]?.Split(' ');
// Add services to the container.

/*
 * REMOTE FAILURE FIX IF YOU NEED IT
 .AddMicrosoftIdentityWebApp(options =>
{
    builder.Configuration.GetSection("AzureAD").Bind(options);
    options.Events.OnRemoteFailure = (context => { context.Response.Redirect("/"); context.HandleResponse(); return Task.CompletedTask; });
})
 * 
 */

builder.Services.AddAuthentication(OpenIdConnectDefaults.AuthenticationScheme)
    //.AddMicrosoftIdentityWebApp(builder.Configuration.GetSection("AzureAd"))
    .AddMicrosoftIdentityWebApp(options =>
    {
        builder.Configuration.GetSection("AzureAD").Bind(options);
        options.Events.OnRemoteFailure = RemoteAuthFail;
    })
        .EnableTokenAcquisitionToCallDownstreamApi(initialScopes)
            .AddMicrosoftGraph(builder.Configuration.GetSection("MicrosoftGraph"))
            .AddInMemoryTokenCaches();
builder.Services.AddControllersWithViews()
    .AddMicrosoftIdentityUI();

builder.Services.AddAuthorization(options =>
{
    // By default, all incoming requests will be authorized according to the default policy
    //options.FallbackPolicy = options.DefaultPolicy;

});

//Set the return page for the Sign Out event.
builder.Services.Configure<OpenIdConnectOptions>(OpenIdConnectDefaults.AuthenticationScheme, options =>
{
    options.Events.OnSignedOutCallbackRedirect = async context =>
    {
        context.HttpContext.Response.Redirect("/BW_Portal");
        context.HandleResponse();
    };
    /*options.Events.OnRedirectToIdentityProvider = async context =>
    {
        context.HttpContext.Response.Redirect("/counter");
        await Task.Yield();
        //context.HandleResponse();
    };*/

});

Task RemoteAuthFail(RemoteFailureContext context)
{
    context.Response.Redirect("/");
    context.HandleResponse();

    return Task.CompletedTask;
}

builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor()
    .AddMicrosoftIdentityConsentHandler();
builder.Services.AddSingleton<WeatherForecastService>();
builder.Services.AddSingleton<SQLService>();
builder.Services.AddSingleton<SQLServiceSER>();
builder.Services.AddScoped<IMailService, MailService>();

builder.Services.AddMemoryCache();
builder.Services.AddSingleton<CacheService>();

builder.Services.AddHttpClient<LinkPreviewService>();

builder.Services.AddMudServices();


//builder.Services.AddIdentity<IdentityUser,IdentityRole>();
//builder.Services.AddDefaultIdentity<IdentityUser>().AddRoles<IdentityRole>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization(); //Commenting out this line prevents automatic sign in (Good for Parent Portal)

app.MapControllers();
app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();
