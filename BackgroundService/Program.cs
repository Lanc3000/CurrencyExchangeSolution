using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Xml;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddHostedService<CurrencyRateBackgroundService>();

var app = builder.Build();

app.Run();

public class CurrencyRateBackgroundService : BackgroundService
{
    private readonly IServiceProvider _services;
    private readonly HttpClient _httpClient = new();

    public CurrencyRateBackgroundService(IServiceProvider services) => _services = services;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var xml = await _httpClient.GetStringAsync("http://www.cbr.ru/scripts/XML_daily.asp");
                var doc = new XmlDocument();
                doc.LoadXml(xml);

                var rates = new Dictionary<string, decimal>();
                foreach (XmlNode node in doc.SelectNodes("//Valute"))
                {
                    var name = node.SelectSingleNode("CharCode")?.InnerText;
                    var rate = decimal.Parse(node.SelectSingleNode("Value")?.InnerText);
                    rates[name] = rate;
                }

                using var scope = _services.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                // Обновление курсов в БД
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error updating rates");
            }
            await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
        }
    }
}
