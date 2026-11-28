using System.Data.Common;
using Microsoft.Data.Sqlite;

namespace FixDesk.Infrastructure.Persistence
{
    // Creates closed SQLite connections for the Dapper read side.
    public sealed class SqliteConnectionFactory(string connectionString) : ISqliteConnectionFactory
    {
        public DbConnection CreateConnection() => new SqliteConnection(connectionString);
    }
}
