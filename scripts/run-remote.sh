#!/usr/bin/env bash
# รันเว็บโดยใช้ฐานข้อมูลบนเซิร์ฟเวอร์ปลายทาง (environment = Remote)
set -euo pipefail
cd "$(dirname "$0")/../MuangThai.Web"
export PATH="$HOME/.dotnet:$PATH" ASPNETCORE_ENVIRONMENT=Remote
exec dotnet run --no-launch-profile --urls "${URLS:-http://localhost:5099}"
