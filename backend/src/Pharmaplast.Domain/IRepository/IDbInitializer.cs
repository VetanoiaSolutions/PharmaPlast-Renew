namespace Pharmaplast.Domain.IRepository
{
    public interface IDbInitializer
    {
        /// <summary>Seed business/reference data.</summary>
        Task InitializeDatabaseAsync();
        /// <summary>Seed roles + first admin users.</summary>
        Task InitializeIdentityAsync();
    }
}
