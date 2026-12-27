using System;
using ArtemisBanking.Infrastructure.Persistence.Contexts;
using Microsoft.Azure.Functions.Worker;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ControlOfTheDelayIndicator;

public class FunctionControlOfTheDelayIndicator
{
    private readonly ILogger _logger;
    private readonly AppDbContext _db;

    public FunctionControlOfTheDelayIndicator(ILoggerFactory loggerFactory, AppDbContext db)
    {
        _logger = loggerFactory.CreateLogger<FunctionControlOfTheDelayIndicator>();
        _db = db;
    }

    [Function("ControlOfTheDelayIndicator")]
    public async Task Run([TimerTrigger("%TimeTrigger%", RunOnStartup = false)] TimerInfo myTimer)
    {
        _logger.LogInformation("Timer function executed at: {executionTime}", DateTime.UtcNow);

        var affected = await MarkOverdueAsync(DateTime.UtcNow);
        _logger.LogInformation("Cuotas marcadas como atrasadas: {count}", affected);
    }

    public Task<int> MarkOverdueAsync(DateTime now)
    {
        return _db.LoanInstallments
            .Where(c => !c.Pagada && !c.Atrasada && c.FechaPagoProgramada < now)
            .ExecuteUpdateAsync(c => c.SetProperty(x => x.Atrasada, true).SetProperty(x => x.UpdatedAt, now));
    }
}
