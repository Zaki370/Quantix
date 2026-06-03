using Application.Common.Interfaces;
using Infrastructure.Persistence.Context;
using Infrastructure.Persistence.Seed;
using Microsoft.EntityFrameworkCore;

namespace Api;

public class StartupTasks
{
    private readonly ApplicationDbContext _db;
    private readonly IUnitOfWork _uow;

    public StartupTasks(ApplicationDbContext db, IUnitOfWork uow)
    {
        _db = db;
        _uow = uow;
    }

    public async Task RunAllAsync()
    {
        await RunMigrationsAsync();
        await RunSeedDataAsync();
        // Lizenz einmal prüfen und Cache füllen
        //await _licenseCache.IsValidAsync();
    }

    private async Task RunMigrationsAsync()
    {
        await _db.Database.MigrateAsync();
    }

    private async Task RunSeedDataAsync()
    {
        await SeedData.InitializeAsync(_db, _uow);
    }
}
