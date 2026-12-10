using System.Xml.Linq;
using InfraRede.Demo;
using InfraRede.Demo.Components;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.AspNetCore.DataProtection.Repositories;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseStaticWebAssets();
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddDataProtection();
builder.Services.Configure<KeyManagementOptions>(options => options.XmlRepository = new DemoKeyRepository());
builder.Services.AddSingleton<StationStore>();

var app = builder.Build();
app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();

// Keep the demo's antiforgery keys in memory along with the station data.
sealed class DemoKeyRepository : IXmlRepository
{
    private readonly Lock gate = new();
    private readonly List<XElement> keys = [];

    public IReadOnlyCollection<XElement> GetAllElements()
    {
        lock (gate)
            return keys.Select(key => new XElement(key)).ToArray();
    }

    public void StoreElement(XElement element, string friendlyName)
    {
        lock (gate)
            keys.Add(new XElement(element));
    }
}
