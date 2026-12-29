#!/bin/sh
# Mentés a szerveren: sh tools/backup.sh
set -e
cd "$(dirname "$0")/.."
# A mentésben személyes adat és titok van: csak a tulajdonosa olvassa.
umask 077
stamp=$(date +%Y%m%d-%H%M)
mkdir -p backup
docker compose exec -T db bash -c '/opt/mssql-tools18/bin/sqlcmd -C -b -U sa \
    -P "$MSSQL_SA_PASSWORD" -Q "BACKUP DATABASE Workshop
    TO DISK = N'\''/var/opt/mssql/data/workshop.bak'\'' WITH INIT, CHECKSUM"'
docker compose cp db:/var/opt/mssql/data/workshop.bak "backup/$stamp.bak"
docker compose exec -T web tar -cz -C /data . > "backup/$stamp-data.tar.gz"
cp .env "backup/$stamp.env"
