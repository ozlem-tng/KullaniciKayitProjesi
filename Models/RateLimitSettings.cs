namespace KullaniciKayitProjesi.Models;

public class RateLimitSettings
{
    public int ManualCheckIntervalSeconds { get; set; } = 5;
    public int MaxRequestsPerUser { get; set; } = 1;
} 