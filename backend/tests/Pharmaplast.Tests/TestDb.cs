using Microsoft.EntityFrameworkCore;
using Pharmaplast.Infrastructure.Persistence;
using Pharmaplast.Infrastructure.Persistence.Repositories;

namespace Pharmaplast.Tests
{
    /// <summary>
    /// Service tests run the REAL UnitOfWork/repositories on EF Core's InMemory provider (fresh DB per test),
    /// so no Postgres is needed. Constraints that only Postgres enforces (unique indexes, FKs) are NOT checked here -
    /// the services check them explicitly (AnyAsync) so the rule is still tested.
    /// </summary>
    public static class TestDb
    {
        public static UnitOfWork NewUnitOfWork()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new UnitOfWork(new AppDbContext(options));
        }
    }
}
