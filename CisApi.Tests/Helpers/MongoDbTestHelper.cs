using CisApi.Data;
using Mongo2Go;
using MongoDB.Driver;

namespace CisApi.Tests.Helpers;

public class MongoDbTestHelper : IDisposable
{
    private readonly MongoDbRunner _runner;
    public MongoDbContext Context { get; }

    public MongoDbTestHelper()
    {
        _runner = MongoDbRunner.Start();
        
        var client = new MongoClient(_runner.ConnectionString);
        Context = new MongoDbContext(
            _runner.ConnectionString,
            "test_db_" + Guid.NewGuid().ToString("N")
        );
    }

    public void Dispose() => _runner.Dispose();
}