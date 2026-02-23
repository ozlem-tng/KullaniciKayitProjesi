using System.Diagnostics;
using System.Net;

namespace KullaniciKayitProjesi.Services;

public class UptimeMonitoringService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<UptimeMonitoringService> _logger;
    private readonly HttpClient _httpClient;

    public UptimeMonitoringService(
        IServiceProvider serviceProvider, 
        ILogger<UptimeMonitoringService> logger,
        HttpClient httpClient)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
        _httpClient = httpClient;
        _httpClient.Timeout = TimeSpan.FromSeconds(30);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await CheckAllUptimes();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Uptime monitoring sırasında hata oluştu");
            }

            // Her 5 dakikada bir kontrol et
            await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
        }
    }

    private async Task CheckAllUptimes()
    {
        using var scope = _serviceProvider.CreateScope();
        var uptimeService = scope.ServiceProvider.GetRequiredService<UptimeService>();

        var uptimes = await uptimeService.GetAllUptimesAsync();

        foreach (var uptime in uptimes)
        {
            try
            {
                var (isActive, responseTime, statusCode) = await CheckUrl(uptime.Domain);
                await uptimeService.UpdateUptimeStatusAsync(uptime.Id!, isActive, responseTime, statusCode);
                
                _logger.LogInformation($"Uptime kontrol edildi: {uptime.Domain} - {(isActive ? "Aktif" : "İnaktif")}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Uptime kontrol hatası: {uptime.Domain}");
                await uptimeService.UpdateUptimeStatusAsync(uptime.Id!, false);
            }
        }
    }

    private async Task<(bool isActive, int responseTime, int statusCode)> CheckUrl(string url)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            // URL formatını kontrol et ve düzelt
            if (!url.StartsWith("http://") && !url.StartsWith("https://"))
            {
                url = "http://" + url;
            }

            var response = await _httpClient.GetAsync(url);
            stopwatch.Stop();

            var isActive = response.IsSuccessStatusCode;
            var responseTime = (int)stopwatch.ElapsedMilliseconds;
            var statusCode = (int)response.StatusCode;

            return (isActive, responseTime, statusCode);
        }
        catch (HttpRequestException)
        {
            stopwatch.Stop();
            return (false, (int)stopwatch.ElapsedMilliseconds, 0);
        }
        catch (TaskCanceledException)
        {
            stopwatch.Stop();
            return (false, (int)stopwatch.ElapsedMilliseconds, 408); // Request Timeout
        }
        catch
        {
            stopwatch.Stop();
            return (false, (int)stopwatch.ElapsedMilliseconds, 0);
        }
    }
} 