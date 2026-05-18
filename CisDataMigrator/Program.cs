using CisApi.Models;
using Dapper;
using MongoDB.Bson;
using MongoDB.Driver;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Crypto;
using Serilog;
using System.Data;
using DotNetEnv;


Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateLogger();


Env.TraversePath().Load();

Log.Information("Diretório Atual: {Dir}", Directory.GetCurrentDirectory());


string? mysqlConnStr = Environment.GetEnvironmentVariable("MYSQL_CONNECTION");
string? mongoConnStr = Environment.GetEnvironmentVariable("MongoDBConnectionString"); 
string? dbName       = Environment.GetEnvironmentVariable("MongoDBDatabaseName");


if (string.IsNullOrEmpty(mysqlConnStr) || string.IsNullOrEmpty(mongoConnStr))
{
    Log.Error("ERRO CRÍTICO: Variáveis de ambiente não carregadas. Verifique o arquivo .env");
    Log.Information("DICA: Certifique-se que o .env não tem espaços em volta do '=' e que o nome das chaves está correto.");
    return; // Encerra aqui para evitar o crash de NullParameter
}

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
        
        ValidateMigration(mysqlConn, mongoDb);
        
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

    var ideas = conn.Query("SELECT * FROM ideas").ToList();
    var votes = conn.Query("SELECT * FROM votes").ToList();

    var collection = db.GetCollection<BsonDocument>("ideas");

    if (!ideas.Any()) return;

    var votesByIdea = votes
        .Select(v => (IDictionary<string, object>)v)
        .GroupBy(v => Convert.ToInt64(v["idea_id"]))
        .ToDictionary(
            g => g.Key,
            g => g.ToList()
        );

    var updates = ideas.Select(idea =>
    {
        var row = (IDictionary<string, object>)idea;

        var ideaId = Convert.ToInt64(row["id"]);

        var ideaBson = new BsonDocument
        {
            ["_id"] = ideaId,
            ["topic_id"] = row.ContainsKey("topic_id") && row["topic_id"] != null
                ? Convert.ToInt64(row["topic_id"])
                : 0,
            ["content"] = row.ContainsKey("content") && row["content"] != null
                ? row["content"].ToString()
                : "",
            ["author_login"] = row.ContainsKey("author") && row["author"] != null
                ? row["author"].ToString()
                : "",
            ["created_at"] = row.ContainsKey("created_at") && row["created_at"] != null
                ? BsonValue.Create(row["created_at"])
                : BsonNull.Value
        };

        var relatedVotes = votesByIdea.ContainsKey(ideaId)
            ? votesByIdea[ideaId].Select(v => new BsonDocument
                {
                    ["_id"] = Convert.ToInt64(v["id"]),
                    ["idea_id"] = Convert.ToInt64(v["idea_id"]),
                    ["user_login"] = v.ContainsKey("user_login") ? v["user_login"]?.ToString() : "",
                    ["created_at"] = v.ContainsKey("created_at") ? BsonValue.Create(v["created_at"]) : BsonNull.Value
                }).ToList<BsonValue>()
            : new List<BsonValue>();

        ideaBson["votes"] = new BsonArray(relatedVotes);

        return new ReplaceOneModel<BsonDocument>(
            new BsonDocument("_id", ideaId),
            ideaBson
        )
        { IsUpsert = true };
    }).ToList();

    if (updates.Any())
        collection.BulkWrite(updates);
}

void ValidateMigration(IDbConnection conn, IMongoDatabase db)
{
    Log.Information("========== Validando Migração ==========");

    // contagens MySQL
    var mysqlTopics = conn.ExecuteScalar<long>("SELECT COUNT(*) FROM topics");
    var mysqlIdeas  = conn.ExecuteScalar<long>("SELECT COUNT(*) FROM ideas");
    var mysqlVotes  = conn.ExecuteScalar<long>("SELECT COUNT(*) FROM votes");

    // contagens MongoDB
    var mongoTopics = db.GetCollection<BsonDocument>("topics")
        .CountDocuments(_ => true);

    var mongoIdeas = db.GetCollection<BsonDocument>("ideas")
        .CountDocuments(_ => true);

    // votes estão embutidos nas ideas — soma os arrays
    var mongoVotes = db.GetCollection<BsonDocument>("ideas")
        .Find(_ => true)
        .ToList()
        .Sum(doc => doc.Contains("votes") ? doc["votes"].AsBsonArray.Count : 0);

    // checksum de IDs — garante que não houve perda de registros específicos
    var mysqlTopicIds = conn
        .Query<long>("SELECT id FROM topics ORDER BY id")
        .ToList();

    var mongoTopicIds = db.GetCollection<BsonDocument>("topics")
        .Find(_ => true)
        .Project(Builders<BsonDocument>.Projection.Include("_id"))
        .ToList()
        .Select(d => d["_id"].ToInt64())
        .OrderBy(id => id)
        .ToList();

    var mysqlIdeaIds = conn
        .Query<long>("SELECT id FROM ideas ORDER BY id")
        .ToList();

    var mongoIdeaIds = db.GetCollection<BsonDocument>("ideas")
        .Find(_ => true)
        .Project(Builders<BsonDocument>.Projection.Include("_id"))
        .ToList()
        .Select(d => d["_id"].ToInt64())
        .OrderBy(id => id)
        .ToList();

    // resultados
    var topicsOk = mysqlTopics == mongoTopics && mysqlTopicIds.SequenceEqual(mongoTopicIds);
    var ideasOk  = mysqlIdeas  == mongoIdeas  && mysqlIdeaIds.SequenceEqual(mongoIdeaIds);
    var votesOk  = mysqlVotes  == mongoVotes;

    Log.Information("Topics  — MySQL: {M} | MongoDB: {D} | IDs: {I} | {R}",
        mysqlTopics, mongoTopics,
        topicsOk ? "✔ OK" : "✘ DIVERGÊNCIA",
        topicsOk ? "✔ OK" : "✘ FALHOU");

    Log.Information("Ideas   — MySQL: {M} | MongoDB: {D} | IDs: {I} | {R}",
        mysqlIdeas, mongoIdeas,
        ideasOk ? "✔ OK" : "✘ DIVERGÊNCIA",
        ideasOk ? "✔ OK" : "✘ FALHOU");

    Log.Information("Votes   — MySQL: {M} | MongoDB: {D} (embutidos) | {R}",
        mysqlVotes, mongoVotes,
        votesOk ? "✔ OK" : "✘ DIVERGÊNCIA");

    if (!topicsOk || !ideasOk || !votesOk)
        throw new Exception("Validação falhou — dados divergentes entre MySQL e MongoDB.");

    //nome do banco no qual foi enviado os dados
    Log.Information("Banco de dados: " + dbName);
    Log.Information("✔ Checksum OK — todos os dados foram migrados com integridade.");
    Log.Information("========================================");
}