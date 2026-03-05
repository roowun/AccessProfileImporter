using AccessProfileImporter.Api.Models;
using AccessProfileImporter.Api.Data.Repositories;

namespace AccessProfileImporter.Api.Data;

public interface IUnitOfWork : IDisposable
{
    IRepository<Profile> Profiles { get; }
    Task<int> CompleteAsync();
}
