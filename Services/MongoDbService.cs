using Microsoft.Extensions.Options;
using MongoDB.Driver;
using KullaniciKayitProjesi.Models;

namespace KullaniciKayitProjesi.Services;

public class MongoDbService
{
    private readonly IMongoDatabase _database;
    private readonly MongoDbSettings _settings;

    public MongoDbService(IOptions<MongoDbSettings> settings, IConfiguration configuration)
    {
        _settings = settings.Value;
        var connectionString = configuration.GetConnectionString("MongoDb");
        var client = new MongoClient(connectionString);
        _database = client.GetDatabase(_settings.DatabaseName);
    }

    public IMongoCollection<User> Users => 
        _database.GetCollection<User>(_settings.UsersCollectionName);

    public IMongoCollection<Uptime> Uptimes => 
        _database.GetCollection<Uptime>(_settings.UptimesCollectionName);
} 