#!/usr/bin/env bash
# ใช้: scripts/restore-db.sh MTI_MOTORQA_OLD_xxx.bak   (ไฟล์ต้องอยู่ในโฟลเดอร์ ./backup)
set -euo pipefail
BAK="${1:?ระบุชื่อไฟล์ .bak ใน ./backup}"
SA="${MSSQL_SA_PASSWORD:?ตั้ง MSSQL_SA_PASSWORD ให้ตรงกับที่ใช้เปิด container}"
q() { docker exec mtisql /opt/mssql-tools18/bin/sqlcmd -C -S localhost -U sa -P "$SA" "$@"; }
LOGICAL=$(q -h -1 -W -s '|' -Q "SET NOCOUNT ON; RESTORE FILELISTONLY FROM DISK='/backup/$BAK'" | awk -F'|' '{print $1"|"$3}')
DATA=$(echo "$LOGICAL" | awk -F'|' '$2=="D"{print $1}'); LOG=$(echo "$LOGICAL" | awk -F'|' '$2=="L"{print $1}')
q -Q "RESTORE DATABASE MTI_MOTORQA_OLD FROM DISK='/backup/$BAK' WITH MOVE '$DATA' TO '/var/opt/mssql/data/MTI_MOTORQA_OLD.mdf', MOVE '$LOG' TO '/var/opt/mssql/data/MTI_MOTORQA_OLD_log.ldf', REPLACE"
echo "restored. ตั้งค่า: dotnet user-secrets set ConnectionStrings:MuangThaiDemoConnectionString \"Data Source=localhost,1433;Initial Catalog=MTI_MOTORQA_OLD;User ID=sa;Password=$SA;TrustServerCertificate=True\""
