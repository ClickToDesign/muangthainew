# ---- build + publish (Angular ถูก build ใน dotnet publish ผ่าน target BuildClientApp) ----
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
RUN apt-get update && apt-get install -y --no-install-recommends curl ca-certificates && \
    curl -fsSL https://deb.nodesource.com/setup_22.x | bash - && apt-get install -y nodejs && rm -rf /var/lib/apt/lists/*
WORKDIR /src
COPY MuangThai.Web/ MuangThai.Web/
RUN dotnet publish MuangThai.Web/MuangThai.Web.csproj -c Release -o /out

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /out .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
# ที่เก็บไฟล์/คีย์ต้องเป็น volume ถาวรและอยู่นอก artifact: Storage__PrivateRoot, Storage__DataProtectionKeys
VOLUME ["/app/Storage"]
# ตั้งค่าผ่าน environment: ConnectionStrings__MuangThaiDemoConnectionString, AppSettings__MTIUsername, ...
HEALTHCHECK CMD wget -qO- http://localhost:8080/health/live || exit 1
ENTRYPOINT ["dotnet", "MuangThai.Web.dll"]
