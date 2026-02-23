using Microsoft.Extensions.Options;
using KullaniciKayitProjesi.Models;
using System.Collections.Concurrent;

namespace KullaniciKayitProjesi.Services;

public class RateLimitService
{
    private readonly RateLimitSettings _settings;
    private readonly ConcurrentDictionary<string, DateTime> _lastRequestTimes;

    public RateLimitService(IOptions<RateLimitSettings> settings)
    {
        _settings = settings.Value;
        _lastRequestTimes = new ConcurrentDictionary<string, DateTime>();
    }

    public bool IsRequestAllowed(string userId)
    {
        var now = DateTime.UtcNow;
        
        if (_lastRequestTimes.TryGetValue(userId, out var lastRequestTime))
        {
            var timeDifference = now - lastRequestTime;
            if (timeDifference.TotalSeconds < _settings.ManualCheckIntervalSeconds)
            {
                return false; // Rate limit exceeded
            }
        }

        _lastRequestTimes.AddOrUpdate(userId, now, (key, oldValue) => now);
        return true;
    }

    public double GetRemainingCooldownSeconds(string userId)
    {
        if (_lastRequestTimes.TryGetValue(userId, out var lastRequestTime))
        {
            var now = DateTime.UtcNow;
            var timeDifference = now - lastRequestTime;
            var remainingSeconds = _settings.ManualCheckIntervalSeconds - timeDifference.TotalSeconds;
            return Math.Max(0, remainingSeconds);
        }

        return 0;
    }

    public int GetIntervalSeconds()
    {
        return _settings.ManualCheckIntervalSeconds;
    }
} 