namespace FixDesk.Application.Common
{
    // Shared guard: repository null results become a friendly missing-entity error.
    public static class Ensure
    {
        public static TEntity Found<TEntity>(TEntity? entity, string what) where TEntity : class
            => entity ?? throw new InvalidOperationException($"{what} was not found.");
    }
}
