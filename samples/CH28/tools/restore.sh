#!/bin/sh
# Visszaállítás, a mostani adatokat FELÜLÍRJA: sh tools/restore.sh 20261225-0300
set -e
cd "$(dirname "$0")/.."
docker compose up -d --no-build --wait db
# Amíg az oldal fut, az adatbázist nem lehet lecserélni.
docker compose stop web
docker compose cp "backup/$1.bak" db:/var/opt/mssql/data/workshop.bak
docker compose exec -T -u root db chown 10001 /var/opt/mssql/data/workshop.bak
docker compose exec -T db bash -c '/opt/mssql-tools18/bin/sqlcmd -C -b -U sa \
    -P "$MSSQL_SA_PASSWORD" -Q "RESTORE DATABASE Workshop
    FROM DISK = N'\''/var/opt/mssql/data/workshop.bak'\'' WITH REPLACE, CHECKSUM"'
docker compose run --rm --no-deps -T --entrypoint tar web -xz -C /data \
    < "backup/$1-data.tar.gz"
docker compose up -d --no-build
