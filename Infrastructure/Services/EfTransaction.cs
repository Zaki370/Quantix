using Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore.Storage;

namespace Infrastructure.Services;

public class EfTransaction : ITransaction
{
    private readonly IDbContextTransaction _tx;

    public EfTransaction(IDbContextTransaction tx)
    {
        _tx = tx;
    }

    public Task CommitAsync(CancellationToken ct = default)
        => _tx.CommitAsync(ct);

    public Task RollbackAsync(CancellationToken ct = default)
        => _tx.RollbackAsync(ct);

    public ValueTask DisposeAsync()
        => _tx.DisposeAsync();
}