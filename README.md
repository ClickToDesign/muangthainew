# MuangThai (รุ่นอัปเกรด)

| โฟลเดอร์ | เทคโนโลยี |
|---|---|
| `MuangThai.Web/` | ASP.NET Core MVC บน **.NET 10 (LTS)**, EF Core 10, log4net 3, RestSharp 114, ClosedXML 0.105, QuestPDF, ImageSharp |
| `MuangThai.Client/` | **Angular 22** (standalone, signals) |

โปรเจกต์เดิม (`clicktodesign-muangthaiweb-…/MuangThai.Web`) ไม่ถูกแก้ไข

## รัน
```bash
# ตั้งค่า (เก็บใน user-secrets ไม่อยู่ในไฟล์โปรเจกต์)
cd MuangThai.Web
dotnet user-secrets set "ConnectionStrings:MuangThaiDemoConnectionString" "<connection string>"
dotnet run --urls http://localhost:5099

cd ../MuangThai.Client && npm start      # http://localhost:4200 (proxy ไป :5099)
```
ตรวจ EF model โดยไม่ต้องต่อ DB: `dotnet run -- --validate-model`

## Frontend (Angular 22)
build ลงใน ASP.NET: `cd MuangThai.Client && npm run build:web` แล้วเปิด `http://localhost:5099/app/`
หน้าที่ย้ายแล้ว: หน้าแรก, ติดต่อเรา, ข่าว (+รายละเอียด), เกี่ยวกับเรา, login/register/forget, ข้อมูลส่วนตัว,
เช็คเบี้ย → ผลค้นหา → เปรียบเทียบ → สร้างใบคำขอ (BuyInsure) → ช่องทางชำระเงิน, ใบคำขอ (Order), รายละเอียดใบคำขอ, ข้อเสนอ (+PDF), รายงาน, ผู้ดูแลเว็บไซต์

## ข้อจำกัดที่ทราบ
- `api-uat.muangthaiinsurance.com` (คำนวณเบี้ย พ.ร.บ., วันหยุด) ต้องเรียกจากเครือข่ายที่ได้รับอนุญาต — จากเครื่องพัฒนานี้ timeout
- หน้า Razor + AngularJS เดิมยังอยู่ (ใช้งานได้) จนกว่าจะ UAT หน้า Angular ครบ แล้วจึงลบ `wwwroot/Content/bower_components` และ Views

## ฐานข้อมูล (ปัจจุบัน)
ใช้ฐานข้อมูล **KS** บนเซิร์ฟเวอร์ `210.1.60.34,14333` (environment `Remote`): `scripts/set-remote-db.sh` → `scripts/check-remote-db.sh` → `scripts/run-remote.sh`
ตั้งแต่โหลดข้อมูลจาก `.bak` เข้า KS แล้ว (72 ตาราง 56,874 แถว) ลบ Docker/SQL Server ในเครื่องแล้ว ถ้าต้องการฐานข้อมูลในเครื่องอีก ใช้ `docker-compose.yml` + `scripts/restore-db.sh`

## (เดิม) ฐานข้อมูลสำหรับพัฒนาในเครื่องด้วย Docker
SQL Server 2022 ใน Docker (Colima) ชื่อ container `mtisql` restore จาก `MTI_MOTORQA_OLD_25691202-1.bak`:
```bash
colima start --arch aarch64 --vm-type vz --vz-rosetta --cpu 4 --memory 6
docker start mtisql
```
connection string อยู่ใน user-secrets (รันด้วย `ASPNETCORE_ENVIRONMENT=Development`)
ตัวช่วยตรวจ PDF: `dotnet run -- --render-quotation <เลขที่> out.pdf` และ `--render-application <PolOrderID> out.pdf`

## รันทดสอบในเครื่อง (checklist)
```bash
docker compose up -d db && scripts/restore-db.sh <ไฟล์.bak>          # ไฟล์ .bak ใส่ใน ./backup
cd MuangThai.Web && export ASPNETCORE_ENVIRONMENT=Development
dotnet user-secrets set "ConnectionStrings:MuangThaiDemoConnectionString" "Data Source=localhost,1433;Initial Catalog=MTI_MOTORQA_OLD;User ID=sa;Password=<รหัสผ่าน sa ของ container>;TrustServerCertificate=True"
dotnet run --urls http://localhost:5099      # UI ใหม่: /app/   (เปิดเป็นหน้าแรก: Features:UseAngularSpa=true)
cd ../MuangThai.Tests && dotnet test         # unit test
```
สิ่งที่ควรลองด้วยตัวเอง: เช็คเบี้ย → ผลค้นหา → เปรียบเทียบ → สร้างใบเสนอราคา(PDF) → ซื้อ (BuyInsure + พ.ร.บ. ต้องเข้าถึง api-uat ได้) → ใบคำขอ (ไฟล์แนบ/ส่งเมล/ออกกรมธรรม์) → รายงาน → Admin → /Migration

## Deploy
`docker build -t muangthai .` (build Angular + publish .NET ให้เอง) · ตั้งค่าผ่าน environment variables เช่น
`ConnectionStrings__MuangThaiDemoConnectionString`, `AppSettings__MTIUsername`, `AppSettings__MTIPassword` ...
