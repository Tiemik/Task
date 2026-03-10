using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using TerminalDictionary.DTOs;
using TerminalDictionary.Mappers;
using TerminalDictionary.Data;

namespace TerminalDictionary.Services;

public class TerminalImportService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<TerminalImportService> _logger;
    private readonly string _filePath;

    public TerminalImportService(
        IServiceProvider serviceProvider,
        ILogger<TerminalImportService> logger,
        IConfiguration configuration)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;

        var relativePath = configuration["ImportSettings:FilePath"] ?? "files/terminals.json";
        _filePath = Path.Combine(AppContext.BaseDirectory, relativePath);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var delay = CalculateDelayUntilNextRun();
                _logger.LogInformation("Ожидание до 02:00 MSK: {Hours:F2} часов.", delay.TotalHours);

                await Task.Delay(delay, stoppingToken);
                await ImportDataAsync(stoppingToken);
            }
            catch (TaskCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                LogEvent("ERROR", $"Ошибка импорта: {ex.Message}");
                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
            }
        }
    }

    private TimeSpan CalculateDelayUntilNextRun()
    {
        var mskZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Moscow");
        var nowMsk = TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, mskZone);
        var nextRunMsk = nowMsk.Date.AddHours(2);

        if (nowMsk > nextRunMsk)
            nextRunMsk = nextRunMsk.AddDays(1);

        return nextRunMsk - nowMsk;
    }

    private async Task ImportDataAsync(CancellationToken stoppingToken)
    {
        if (!File.Exists(_filePath))
        {
            _logger.LogWarning("Файл не найден по пути: {Path}", _filePath);
            return;
        }

        using var fileStream = File.OpenRead(_filePath);
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var root = await JsonSerializer.DeserializeAsync<TerminalRootDto>(fileStream, options, stoppingToken);

        if (root?.Cities == null) return;

        var newOffices = root.Cities
            .SelectMany(c => c.Terminals?.Terminal?.Select(t => OfficeMapper.MapToOffice(c, t)) ?? [])
            .ToList();

        LogEvent("INFO", $"Загружено {newOffices.Count} терминалов из JSON");

        using var scope = _serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<DellinDictionaryDbContext>();

        using var transaction = await dbContext.Database.BeginTransactionAsync(stoppingToken);
        try
        {
            var oldCount = await dbContext.Offices.CountAsync(stoppingToken);

            await dbContext.Phones.ExecuteDeleteAsync(stoppingToken);
            await dbContext.Offices.ExecuteDeleteAsync(stoppingToken);

            LogEvent("INFO", $"Удалено {oldCount} старых записей");

            await dbContext.Offices.AddRangeAsync(newOffices, stoppingToken);
            await dbContext.SaveChangesAsync(stoppingToken);
            await transaction.CommitAsync(stoppingToken);

            LogEvent("INFO", $"Сохранено {newOffices.Count} новых терминалов");
        }
        catch
        {
            await transaction.RollbackAsync(stoppingToken);
            throw;
        }
    }

    private void LogEvent(string level, string message)
    {
        var time = DateTimeOffset.Now.ToString("yyyy-MM-dd HH:mm:ss");
        if (level == "ERROR") _logger.LogError("{Time} ERROR: {Message}", time, message);
        else _logger.LogInformation("{Time} INFO: {Message}", time, message);
    }
}
