using System.Data.Common;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace WorkshopWeb.Data;

// C.2: az Update-Database MariaDB-n enélkül hibával leáll.
// A MariaDB két ponton tér el attól, amit a MySQL-szolgáltató a migráció
// zárolásánál vár: a -1 (korlátlan várakozás) nála hibás érték, és a válasz int.
public class MariaDbLockInterceptor : DbCommandInterceptor
{
    public override InterceptionResult<object> ScalarExecuting(DbCommand command,
        CommandEventData eventData, InterceptionResult<object> result)
    {
        if (command.CommandText.StartsWith("SELECT GET_LOCK(", StringComparison.Ordinal))
        {
            command.CommandText = command.CommandText.Replace(",-1)", ",60)");
        }
        return result;
    }

    public override object? ScalarExecuted(DbCommand command,
        CommandExecutedEventData eventData, object? result)
    {
        return command.CommandText.StartsWith("SELECT GET_LOCK(", StringComparison.Ordinal)
            && result is int value
            ? (long)value
            : result;
    }
}
