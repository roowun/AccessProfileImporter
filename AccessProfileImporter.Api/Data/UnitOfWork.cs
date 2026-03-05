using AccessProfileImporter.Api.Models;
using AccessProfileImporter.Api.Data.Repositories;

namespace AccessProfileImporter.Api.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    private IRepository<Profile>? _profiles;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
    }

    public IRepository<Profile> Profiles => _profiles ??= new EfRepository<Profile>(_context);

    public async Task<int> CompleteAsync() => await _context.SaveChangesAsync();

    public void Dispose() => _context.Dispose();
}
