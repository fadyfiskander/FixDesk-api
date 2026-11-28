using System.Data.Common;

namespace FixDesk.Infrastructure.Persistence
{
    // One place that knows how to create SQLite read connections (file path, settings).
    // The returned connection is closed; Dapper opens it per command.
    public interface ISqliteConnectionFactory
    {
        DbConnection CreateConnection();
    }
}
