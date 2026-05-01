using CisApi.Models;
using Dapper;
using MongoDB.Bson;
using MongoDB.Driver;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Crypto;
using Serilog;
using System.Data;
using DotNetEnv;

Env.Load(); 
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateLogger();

string mysqlConnStr = Environment.GetEnvironmentVariable("MYSQL_CONNECTION")!;
string mongoConnStr = Environment.GetEnvironmentVariable("MongoDB__ConnectionString")!;
string dbName       = Environment.GetEnvironmentVariable("MongoDB__DatabaseName")!;

try
{
    Log.Information("Iniciando Migração...");

    
    var settings = MongoClientSettings.FromConnectionString(mongoConnStr);
    settings.SslSettings = new SslSettings
    {
        EnabledSslProtocols = System.Security.Authentication.SslProtocols.Tls12
    };
    settings.AllowInsecureTls = true;

    var mongoClient = new MongoClient(settings);
    var mongoDb = mongoClient.GetDatabase(dbName);

    using (var mysqlConn = new MySqlConnection(mysqlConnStr))
    {
        mysqlConn.Open();

        // 1. Migração de Topics
        MigrateCollection<Topic>(mysqlConn, mongoDb, "topics");

        // 2. Migração de Ideas + Votes
        MigrateIdeasAggregated(mysqlConn, mongoDb);

        Log.Information("Migração finalizada!");
    }
}
catch (Exception ex)
{
    Log.Error($"Falha: {ex.Message}");
}
finally
{
    Log.CloseAndFlush();
}

void MigrateCollection<T>(IDbConnection conn, IMongoDatabase db, string tableName) where T : class
{
    Log.Information($"Processando: {tableName}...");
    var data = conn.Query<T>($"SELECT * FROM {tableName}").ToList();
    var collection = db.GetCollection<BsonDocument>(tableName);

    if (!data.Any()) return;

    var updates = data.Select(item => {
        var bson = item.ToBsonDocument();

        // o Driver já mapeou Id -> _id automaticamente
        var id = bson["_id"];

        return new ReplaceOneModel<BsonDocument>(
                new BsonDocument("_id", id), bson)
            { IsUpsert = true };
    }).ToList();

    var result = collection.BulkWrite(updates);
    Log.Information($"✔️ {tableName}: {result.MatchedCount} atualizados, {result.Upserts.Count} novos.");
}

void MigrateIdeasAggregated(IDbConnection conn, IMongoDatabase db)
{
    Log.Information("Processando Ideas + Votes...");

    var ideas = conn.Query<Idea>("SELECT * FROM ideas").ToList();
    var votes = conn.Query<Vote>("SELECT * FROM votes").ToList();
    var collection = db.GetCollection<BsonDocument>("ideas");

    if (!ideas.Any()) return;

    var updates = ideas.Select(idea => {
        var ideaBson = idea.ToBsonDocument();

        var ideaId = BsonValue.Create(idea.GetType().GetProperty("Id")?.GetValue(idea, null) ?? 0);
        ideaBson["_id"] = ideaId;

        // Filtra votos relacionados
        var relatedVotes = votes.Where(v => {
            var vIdeaId = v.GetType().GetProperty("IdeaId")?.GetValue(v, null);
            return vIdeaId?.ToString() == ideaId.ToString();
        }).Select(v => v.ToBsonDocument()).ToList();

        ideaBson["votes"] = new BsonArray(relatedVotes);

        return new ReplaceOneModel<BsonDocument>(
            new BsonDocument("_id", ideaId),
            ideaBson)
        { IsUpsert = true };
    }).ToList();

    if (updates.Any()) collection.BulkWrite(updates);
}