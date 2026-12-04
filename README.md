# MuangThai Web V2

ASP.NET Core (.NET 10) + Angular 22 แบบ Single Project — Angular อยู่ใน `MuangThai.Web/ClientApp/` และถูก build เข้า `wwwroot` ตอน `dotnet publish`

```
MuangThai.Web/
  Controllers/      API (/api/*) + AuthController, FilesController, ReportsController
  Authentication/   Cookie scheme (Member/Admin), Claims, Policies, OrderOwner handler
  Services/         Authentication, Quotation, FileStorage (private storage)
  Reports/          DevExpress reports (Applications / Quotations / PolicyOrders) + DataProviders/Factories
  Integrations/     SOAP/REST ของ MTI
  Data/             EF Core MtiDbContext + Configurations (Database First)
  Middleware/ Filters/ Extensions/   Correlation ID, security headers, CSRF, DI/pipeline
  ClientApp/        Angular
tests/MuangThai.Tests   (อยู่นอก solution: dotnet test tests/MuangThai.Tests)
```

## รัน
- Backend (ฐานข้อมูลบนเซิร์ฟเวอร์): `scripts/run-remote.sh` (ค่าเชื่อมต่อใน `.env`/user-secrets ไม่ commit)
- Dev UI: `cd MuangThai.Web/ClientApp && npm start` (proxy `/api` ไป :5099)
- Publish: `dotnet publish MuangThai.Web -c Release -o out` (ต้องมี Node 22+; `-p:SkipClientBuild=true` เพื่อข้าม)

## ความปลอดภัย
Cookie HttpOnly (idle 30 นาที / absolute 8 ชม., `Auth:SecureCookies=true` บน production), CSRF header `X-XSRF-TOKEN`
(เรียก `GET /api/auth/csrf` หลังล็อกอิน/ออกจากระบบ), Rate limit ที่ login, ไฟล์เอกสารอยู่ `Storage/Private` นอก wwwroot
ดาวน์โหลดผ่าน `/api/files/{id}` และรายงานผ่าน `/api/reports/*/{id}/pdf` พร้อมตรวจเจ้าของเอกสารทุกครั้ง
Health: `/health/live`, `/health/ready`
