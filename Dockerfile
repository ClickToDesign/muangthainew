# ---- build Angular ----
FROM node:22-alpine AS client
WORKDIR /src/MuangThai.Client
COPY MuangThai.Client/package*.json ./
RUN npm ci
COPY MuangThai.Client/ ./
RUN npx ng build --base-href /app/

# ---- publish ASP.NET Core ----
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS web
WORKDIR /src
COPY MuangThai.Web/ MuangThai.Web/
COPY --from=client /src/MuangThai.Client/dist/MuangThai.Client/browser MuangThai.Web/wwwroot/app
RUN dotnet publish MuangThai.Web/MuangThai.Web.csproj -c Release -o /out

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=web /out .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
# ตั้งค่าผ่าน environment: ConnectionStrings__MuangThaiDemoConnectionString, AppSettings__MTIUsername, ...
ENTRYPOINT ["dotnet", "MuangThai.Web.dll"]
