using CisApi.Models;
using Dapper;
using MongoDB.Bson;
using MongoDB.Driver;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Crypto;
using Serilog;
using System.Data;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateLogger();

string mysqlConnStr = "Server=localhost;Port=3307;Database=sd3;Uid=root;Pwd=12345;";
string mongoConnStr = "mongodb+srv://myguelljuan_db_user:12345@cluster0.ulelf5p.mongodb.net/?appName=Cluster0";
string dbName = "sd3_document_db";

try
{
    Log.Information("Iniciando Migração...");

    var mongoClient = new MongoClient(mongoConnStr);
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
        // Busca o ID independente de ser maiúsculo ou minúsculo
        var id = bson.Contains("Id") ? bson["Id"] : bson["id"];
        bson["_id"] = id;

        return new ReplaceOneModel<BsonDocument>(new BsonDocument("_id", id), bson) { IsUpsert = true };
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