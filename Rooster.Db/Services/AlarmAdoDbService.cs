using System.Runtime.CompilerServices;
using Gaia.Helpers;
using Gaia.Models;
using Microsoft.Extensions.Logging;
using Nestor.Db.Helpers;
using Nestor.Db.Services;
using Rooster.Contract.Helpers;
using Rooster.Contract.Models;
using Rooster.Contract.Services;

namespace Rooster.Db.Services;

public sealed class AlarmAdoDbService
    : AdoDbService<RoosterGetRequest, RoosterPostRequest, RoosterGetResponse, RoosterPostResponse>,
        IAlarmDbService,
        IAlarmDbCache
{
    public AlarmAdoDbService(IAdoDatabaseFactory factory, ILoggerFactory logger)
        : base(factory, logger.CreateLogger<AlarmAdoDbService>()) { }

    public override ConfiguredValueTaskAwaitable<Result<RoosterGetResponse>> GetAsync(
        RoosterGetRequest request,
        CancellationToken ct
    )
    {
        return GetCore(request, ct).ConfigureAwait(false);
    }

    public ConfiguredValueTaskAwaitable UpdateAsync(RoosterPostRequest source, CancellationToken ct)
    {
        return TaskHelper.ConfiguredCompletedTask;
    }

    public ConfiguredValueTaskAwaitable UpdateAsync(RoosterGetResponse source, CancellationToken ct)
    {
        return TaskHelper.ConfiguredCompletedTask;
    }

    protected override ConfiguredValueTaskAwaitable ExecuteAsync(
        Guid idempotentId,
        RoosterPostResponse response,
        RoosterPostRequest request,
        CancellationToken ct
    )
    {
        return ExecuteCore(request, ct).ConfigureAwait(false);
    }

    private async ValueTask ExecuteCore(RoosterPostRequest request, CancellationToken ct)
    {
        var database = await Factory.CreateAsync(ct);

        await database.ExecuteAsync(
            async command =>
            {
                if (request.Creates.Length != 0)
                    await command.ExecuteNonQueryAsync(
                        request
                            .Creates.Select(x => x.ToAlarmEntity())
                            .ToArray()
                            .CreateInsertQuery(),
                        ct
                    );

                if (request.Edits.Length != 0)
                {
                    await command.ExecuteNonQueryAsync(
                        request
                            .Edits.SelectMany(x => x.ToEditAlarmEntities())
                            .Select(x => x.Id.CreateUpdateAlarmsQuery(x.GetUpdateProperties()))
                            .ToArray(),
                        ct
                    );
                }

                if (request.DeleteIds.Length != 0)
                {
                    await command.ExecuteNonQueryAsync(
                        request.DeleteIds.CreateDeleteAlarmsQuery(),
                        ct
                    );
                }
            },
            ct
        );
    }

    private async ValueTask<Result<RoosterGetResponse>> GetCore(
        RoosterGetRequest request,
        CancellationToken ct
    )
    {
        var database = await Factory.CreateAsync(ct);

        return await database.ExecuteAsync(
            async command =>
            {
                var response = new RoosterGetResponse();

                var alarms = await command
                    .ReadAlarmsAsync(AlarmsExt.SelectQuery, ct)
                    .ToArrayAsync();

                if (request.IsGetAlarms)
                {
                    response.Alarms = alarms.Select(x => x.ToAlarm()).ToArray();
                }

                return response;
            },
            ct
        );
    }
}
