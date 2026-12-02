#!/usr/bin/env bash
# ตรวจว่าเชื่อมต่อฐานข้อมูลปลายทางได้ และมีตารางของ MTI ครบหรือไม่ (อ่านอย่างเดียว ไม่แก้ข้อมูล)
set -euo pipefail
cd "$(dirname "$0")/../MuangThai.Web"
export PATH="$HOME/.dotnet:$PATH" ASPNETCORE_ENVIRONMENT=Remote
dotnet run --no-launch-profile -- --check-db
