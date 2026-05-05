using Microsoft.EntityFrameworkCore;
using CisApi.Models;

namespace CisApi.Data;
using MongoDB.Driver;
using CisApi.Models;

public class MongoDbContext
{
    public IMongoDatabase Database { get; }

   
    public MongoDbContext(IConfiguration configuration)
    {
        var connStr = Environment.GetEnvironmentVariable("MongoDB__ConnectionString")
                      ?? configuration["MongoDB:ConnectionString"]!;
        var dbName  = Environment.GetEnvironmentVariable("MongoDB__DatabaseName")
                      ?? configuration["MongoDB:DatabaseName"]!;

        var client = new MongoClient(connStr);
        Database  = client.GetDatabase(dbName);
    }

    // construtor para testes
    public MongoDbContext(string connectionString, string databaseName)
    {
        var client = new MongoClient(connectionString);
        Database  = client.GetDatabase(databaseName);
    }

    public IMongoCollection<Topic> Topics => Database.GetCollection<Topic>("topics");
    public IMongoCollection<Idea>  Ideas  => Database.GetCollection<Idea>("ideas");
}