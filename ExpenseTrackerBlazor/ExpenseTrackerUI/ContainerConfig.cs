using DataAccess.Clients;
using Domain.Interfaces;
using ExpenseTrackerUI.Auth;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace ExpenseTrackerUI;

public static class ContainerConfig
{
    public static void ConfigureServices(this IServiceCollection services
        ,IConfiguration configuration)
    {
        var apiSettings = configuration.GetSection("ApiSettings");
        services.AddScoped<AuthStateProvider>();
        services.AddScoped<AuthenticationStateProvider>(sp => 
            sp.GetRequiredService<AuthStateProvider>());
        services.AddScoped<IUserSession, UserSession>();
        services.AddScoped<ProtectedSessionStorage>();
        services.AddAuthentication();
        services.AddCascadingAuthenticationState();

    
        services.AddHttpClient<IAuthClient, AuthClient>(c =>
        {
            c.BaseAddress = new Uri(apiSettings.GetSection("BaseAddress").Value);
        });
        services.AddHttpClient<IOperationClient, OperationClient>(c =>
        {
            c.BaseAddress = new Uri(apiSettings.GetSection("BaseAddress").Value);
        });
        
        services.AddHttpClient<ICategoryClient, CategoryClient>(c =>
        {
            c.BaseAddress = new Uri(apiSettings.GetSection("BaseAddress").Value);
        });
        
        services.AddHttpClient<IReportClient, ReportClient>(c =>
        {
            c.BaseAddress = new Uri(apiSettings.GetSection("BaseAddress").Value);
        });
        
        
    }

}