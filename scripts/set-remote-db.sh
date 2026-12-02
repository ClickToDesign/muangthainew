#!/usr/bin/env bash
# ตั้งค่าฐานข้อมูลเซิร์ฟเวอร์ปลายทางเก็บใน user-secrets (นอกโฟลเดอร์โปรเจกต์ ไม่ถูก commit)
# ใช้: scripts/set-remote-db.sh            (จะถามชื่อฐานข้อมูล / user / password)
set -euo pipefail
cd "$(dirname "$0")/../MuangThai.Web"
export PATH="$HOME/.dotnet:$PATH"
SERVER="${REMOTE_DB_SERVER:-210.1.60.34,14333}"
read -r -p "ชื่อฐานข้อมูล (Initial Catalog) : " DB
read -r -p "Username                          : " USER_
read -r -s -p "Password (ไม่แสดงตอนพิมพ์)       : " PASS; echo
[ -n "$DB" ] && [ -n "$USER_" ] && [ -n "$PASS" ] || { echo "ต้องกรอกให้ครบ"; exit 1; }
dotnet user-secrets set "ConnectionStrings:MuangThaiRemote" \
  "Data Source=$SERVER;Initial Catalog=$DB;User ID=$USER_;Password=$PASS;Encrypt=False;TrustServerCertificate=True;Connect Timeout=15" >/dev/null
echo "บันทึกแล้ว (เซิร์ฟเวอร์ $SERVER, ฐานข้อมูล $DB, ผู้ใช้ $USER_)"
echo "รันแอป:  scripts/run-remote.sh"
