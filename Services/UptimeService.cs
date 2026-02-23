using MongoDB.Driver;
using KullaniciKayitProjesi.Models;
using System.Diagnostics;

namespace KullaniciKayitProjesi.Services;

public class UptimeService
{
    private readonly MongoDbService _mongoDbService;
    private readonly HttpClient _httpClient;

    public UptimeService(MongoDbService mongoDbService, HttpClient httpClient)
    {
        _mongoDbService = mongoDbService;
        _httpClient = httpClient;
        _httpClient.Timeout = TimeSpan.FromSeconds(30);
        
        // Gerçek tarayıcı gibi davranması için header'ları ekle
        _httpClient.DefaultRequestHeaders.Add("User-Agent", 
            "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/91.0.4472.124 Safari/537.36");
    }

    public async Task<List<Uptime>> GetUserUptimesAsync(string userId)
    {
        return await _mongoDbService.Uptimes
            .Find(u => u.UserId == userId)
            .SortByDescending(u => u.CreatedAt)
            .ToListAsync();
    }

    public async Task<Uptime> CreateUptimeAsync(string userId, UptimeViewModel model)
    {
        var uptime = new Uptime
        {
            UserId = userId,
            Domain = model.Domain,
            Isim = model.Isim,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            LastChecked = DateTime.UtcNow
        };

        await _mongoDbService.Uptimes.InsertOneAsync(uptime);
        return uptime;
    }

    public async Task<bool> DeleteUptimeAsync(string userId, string uptimeId)
    {
        var result = await _mongoDbService.Uptimes
            .DeleteOneAsync(u => u.Id == uptimeId && u.UserId == userId);
        
        return result.DeletedCount > 0;
    }

    public async Task UpdateUptimeStatusAsync(string uptimeId, bool isActive, int? responseTime = null, int? statusCode = null)
    {
        var update = Builders<Uptime>.Update
            .Set(u => u.IsActive, isActive)
            .Set(u => u.LastChecked, DateTime.UtcNow);

        if (responseTime.HasValue)
            update = update.Set(u => u.ResponseTime, responseTime.Value);
        
        if (statusCode.HasValue)
            update = update.Set(u => u.StatusCode, statusCode.Value);

        await _mongoDbService.Uptimes.UpdateOneAsync(
            u => u.Id == uptimeId, 
            update
        );
    }

    public async Task<List<Uptime>> GetAllUptimesAsync()
    {
        return await _mongoDbService.Uptimes
            .Find(_ => true)
            .ToListAsync();
    }

    public async Task<(bool isActive, int responseTime, int statusCode)> CheckSingleUptimeAsync(string uptimeId, string userId)
    {
        var uptime = await _mongoDbService.Uptimes
            .Find(u => u.Id == uptimeId && u.UserId == userId)
            .FirstOrDefaultAsync();

        if (uptime == null)
            throw new ArgumentException("Uptime not found or access denied");

        var (isActive, responseTime, statusCode) = await CheckUrl(uptime.Domain);
        
        // Update the uptime record with new status
        await UpdateUptimeStatusAsync(uptimeId, isActive, responseTime, statusCode);

        return (isActive, responseTime, statusCode);
    }

    private async Task<(bool isActive, int responseTime, int statusCode)> CheckUrl(string url)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            // URL formatını kontrol et ve düzelt
            if (!url.StartsWith("http://") && !url.StartsWith("https://"))
            {
                url = "https://" + url; // HTTP yerine HTTPS dene
            }

            // Request mesajı oluştur ve additional headers ekle
            using var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Add("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,image/webp,*/*;q=0.8");
            request.Headers.Add("Accept-Language", "en-US,en;q=0.5");
            request.Headers.Add("Accept-Encoding", "gzip, deflate");
            request.Headers.Add("Connection", "keep-alive");
            request.Headers.Add("Upgrade-Insecure-Requests", "1");

            var response = await _httpClient.SendAsync(request);
            stopwatch.Stop();

            var isActive = response.IsSuccessStatusCode;
            var responseTime = (int)stopwatch.ElapsedMilliseconds;
            var statusCode = (int)response.StatusCode;

            return (isActive, responseTime, statusCode);
        }
        catch (HttpRequestException ex)
        {
            stopwatch.Stop();
            // HTTPS başarısız olursa HTTP dene
            if (url.StartsWith("https://"))
            {
                var httpUrl = url.Replace("https://", "http://");
                return await CheckUrlWithHttp(httpUrl, stopwatch.ElapsedMilliseconds);
            }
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

    private async Task<(bool isActive, int responseTime, int statusCode)> CheckUrlWithHttp(string httpUrl, long elapsedMs)
    {
        var stopwatch = Stopwatch.StartNew();
        stopwatch.Start();
        
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, httpUrl);
            request.Headers.Add("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,image/webp,*/*;q=0.8");
            request.Headers.Add("Accept-Language", "en-US,en;q=0.5");
            request.Headers.Add("Accept-Encoding", "gzip, deflate");
            request.Headers.Add("Connection", "keep-alive");
            request.Headers.Add("Upgrade-Insecure-Requests", "1");

            var response = await _httpClient.SendAsync(request);
            stopwatch.Stop();

            var isActive = response.IsSuccessStatusCode;
            var responseTime = (int)(elapsedMs + stopwatch.ElapsedMilliseconds);
            var statusCode = (int)response.StatusCode;

            return (isActive, responseTime, statusCode);
        }
        catch
        {
            stopwatch.Stop();
            return (false, (int)(elapsedMs + stopwatch.ElapsedMilliseconds), 0);
        }
    }
} 