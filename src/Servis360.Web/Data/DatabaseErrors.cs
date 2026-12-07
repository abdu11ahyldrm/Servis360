using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Servis360.Web.Data;

internal static class DatabaseErrors
{
    public static bool IsUnique(DbUpdateException exception, string constraint)
        => exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } error
            && error.ConstraintName == constraint;

    public static bool IsRelationshipConflict(DbUpdateException exception)
        => exception.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.ForeignKeyViolation or PostgresErrorCodes.RestrictViolation
        };
}
