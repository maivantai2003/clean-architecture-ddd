FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY . .
WORKDIR /src/auth-service
# RUN pwd
# RUN ls -la
# RUN find /src -name "*.sln"
RUN dotnet restore auth-service.sln

RUN dotnet publish Auth.WebAPI/Auth.WebAPI.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080

EXPOSE 8080

ENTRYPOINT ["dotnet", "Auth.WebAPI.dll"]