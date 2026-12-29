#!/bin/sh
# Visszaállítási próba egy másik névre: sh tools/restore-check.sh backup/20261225-0300.bak
set -e
cd "$(dirname "$0")/.."
docker compose cp "$1" db:/var/opt/mssql/data/check.bak
docker compose exec -T -u root db chown 10001 /var/opt/mssql/data/check.bak
docker compose exec -T db bash -c '/opt/mssql-tools18/bin/sqlcmd -C -b -U sa \
    -P "$MSSQL_SA_PASSWORD" -Q "
    RESTORE DATABASE WorkshopCheck FROM DISK = N'\''/var/opt/mssql/data/check.bak'\''
    WITH REPLACE, CHECKSUM,
        MOVE '\''Workshop'\'' TO '\''/var/opt/mssql/data/check.mdf'\'',
        MOVE '\''Workshop_log'\'' TO '\''/var/opt/mssql/data/check.ldf'\'';
    SELECT COUNT(*) AS Bookings, MAX(CreatedAt) AS LastBooking FROM WorkshopCheck.dbo.Bookings;
    DROP DATABASE WorkshopCheck;"'
