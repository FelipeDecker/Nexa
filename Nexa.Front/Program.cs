using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Nexa.Catalog.Api.Client;
using Nexa.Catalog.Api.Client.Contracts;
using Nexa.Front;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

var catalogApiBaseUrl = builder.Configuration["CatalogApiBaseUrl"] ?? builder.HostEnvironment.BaseAddress;
builder.Services.AddHttpClient();
builder.Services.AddScoped<IShowsClient>(sp =>
{
    var httpClient = sp.GetRequiredService<IHttpClientFactory>().CreateClient();
    return new ShowsClient(catalogApiBaseUrl, httpClient);
});

await builder.Build().RunAsync();
