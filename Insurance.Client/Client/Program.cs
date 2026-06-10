using Blazored.LocalStorage;
using Insurance.Client.Configs;
using Insurance.Client.Http;
using Insurance.Client.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

namespace Insurance.Client;

public class Program
{
    public static async Task Main(string[] args)
    {
        CultureConfig.Register();

        var builder = WebAssemblyHostBuilder.CreateDefault(args);
        builder.RootComponents.Add<App>("#app");
        builder.RootComponents.Add<HeadOutlet>("head::after");

        builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

        builder.Services.AddSingleton<INavigator, Navigator>();
        builder.Services.AddScoped<IComponentService, ComponentService>();

        var inDevMode = builder.HostEnvironment.IsDevelopment();

        if (inDevMode)
        {
            builder.Services.AddOidcAuthentication(options =>
            {
                options.ProviderOptions.Authority = "https://auth.ojave.com/realms/elevateyou";
                options.ProviderOptions.RedirectUri = "https://localhost:7002/authentication/login-callback";
                options.ProviderOptions.ClientId = "elevate-broker-web";
                options.ProviderOptions.ResponseType = "code";
            });
        }
        else
        {
            builder.Services.AddOidcAuthentication(options =>
            {
                options.ProviderOptions.Authority = "https://auth.ojave.com/realms/elevateyou";
                options.ProviderOptions.RedirectUri = "https://elevateyou-broker.app.demo.ojave.com/authentication/login-callback";
                options.ProviderOptions.ClientId = "elevate-broker-web";
                options.ProviderOptions.ResponseType = "code";
            });
            //builder.Services.AddOidcAuthentication(options =>
            //{
            //    options.ProviderOptions.Authority = "https://auth.ojave.com/realms/elevateyou";
            //    options.ProviderOptions.RedirectUri = "https://elevateprotector.online/authentication/login-callback";
            //    options.ProviderOptions.ClientId = "elevate-web";
            //    options.ProviderOptions.ResponseType = "code";
            //});
        }

        builder.Services.AddHttpLayer();

        builder.Services.AddBlazoredLocalStorage();

        builder.Logging.SetMinimumLevel(LogLevel.Error);

        await builder.Build().RunAsync();
    }
}
