using System.Collections.Frozen;
using Nestor.Db.Models;

namespace Rooster.Contract.Helpers;

public static class RoosterMigration
{
    public static readonly FrozenDictionary<string, SqlQuery> Migrations;

    static RoosterMigration()
    {
        Migrations = new Dictionary<string, SqlQuery>
        {
            {
                "0000_00_00_05_01",
                @"
CREATE TABLE IF NOT EXISTS Alarms (
    Id TEXT PRIMARY KEY NOT NULL,
    Name TEXT NOT NULL CHECK(length(Name) <= 255),
    DueDateTime TEXT NOT NULL,
    IsCompleted INTEGER NOT NULL CHECK(IsCompleted IN (0, 1))
);
"
            },
        }.ToFrozenDictionary();
    }
}
