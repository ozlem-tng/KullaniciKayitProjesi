using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace KullaniciKayitProjesi.Models;

public class Uptime
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("userId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string UserId { get; set; } = string.Empty;

    [BsonElement("domain")]
    public string Domain { get; set; } = string.Empty;

    [BsonElement("isim")]
    public string Isim { get; set; } = string.Empty;

    [BsonElement("isActive")]
    public bool IsActive { get; set; } = true;

    [BsonElement("lastChecked")]
    public DateTime LastChecked { get; set; } = DateTime.UtcNow;

    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [BsonElement("responseTime")]
    public int? ResponseTime { get; set; }

    [BsonElement("statusCode")]
    public int? StatusCode { get; set; }
} 