using System.Collections.Frozen;
using Nestor.Db.Helpers;
using Nestor.Db.LiteDb.Helpers;
using Nestor.Db.Models;
using Rooster.Contract.Helpers;
using Rooster.Contract.Models;
using Rooster.Contract.Services;
using Rooster.Db.Services;
using Zeus.Helpers;

DefaultBsonDocument.AddDefaultBsonDocument(
    nameof(AlarmEntity),
    i => new AlarmEntity { Id = i }.ToBsonDocument()
);

var key = 0;
var migration = new Dictionary<int, SqlQuery>();

foreach (var (_, value) in SqliteMigration.Migrations)
{
    migration.Add(++key, value);
}

foreach (var (_, value) in RoosterMigration.Migrations)
{
    migration.Add(++key, value);
}

foreach (var (_, value) in IdempotenceMigration.Migrations)
{
    migration.Add(++key, value);
}

await WebApplication
    .CreateBuilder(args)
    .CreateAndRunZeusApp<
        IAlarmService,
        AlarmAdoDbService,
        RoosterGetRequest,
        RoosterPostRequest,
        RoosterGetResponse,
        RoosterPostResponse
    >(
        migration.ToFrozenDictionary(),
        "Rooster",
        builder => builder.Services.AddSingleton(RoosterJsonContext.Default.Options)
    );
