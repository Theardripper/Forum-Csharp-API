using Microsoft.EntityFrameworkCore;
using CisApi.Models;

namespace CisApi.Data;
using MongoDB.Driver;
using CisApi.Models;

public class MongoDbContext
{
    private readonly IMongoDatabase _database;

   
    public MongoDbContext(IConfiguration configuration)
    {
        var connStr = Environment.GetEnvironmentVariable("MongoDB__ConnectionString")
                      ?? configuration["MongoDB:ConnectionString"]!;
        var dbName  = Environment.GetEnvironmentVariable("MongoDB__DatabaseName")
                      ?? configuration["MongoDB:DatabaseName"]!;

        var client = new MongoClient(connStr);
        _database  = client.GetDatabase(dbName);
    }

    // construtor para testes
    public MongoDbContext(string connectionString, string databaseName)
    {
        var client = new MongoClient(connectionString);
        _database  = client.GetDatabase(databaseName);
    }

    public IMongoCollection<Topic> Topics => _database.GetCollection<Topic>("topics");
    public IMongoCollection<Idea>  Ideas  => _database.GetCollection<Idea>("ideas");
}